using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Central jet turbine simulation controller.
/// Manages throttle input, RPM, thrust, temperature, and fuel flow.
/// Drives blade rotation speed and engine audio.
/// </summary>
public class EngineController : MonoBehaviour
{
    [Header("=== Engine Parameters ===")]
    [Range(0f, 1f)]
    public float throttle = 0f;

    [Tooltip("Current RPM (read-only at runtime)")]
    public float currentRPM = 0f;

    [Tooltip("Maximum RPM the engine can reach")]
    public float maxRPM = 25000f;

    [Tooltip("How fast the engine spools up (higher = faster response)")]
    public float spoolUpRate = 3000f;

    [Tooltip("How fast the engine spools down")]
    public float spoolDownRate = 2000f;

    [Tooltip("Idle RPM when throttle is at 0")]
    public float idleRPM = 800f;

    [Header("=== Thrust ===")]
    [Tooltip("Maximum thrust in kN")]
    public float maxThrust = 130f;
    public float currentThrust = 0f;

    [Header("=== Temperature ===")]
    [Tooltip("Exhaust Gas Temperature in Celsius")]
    public float currentEGT = 25f;
    public float maxEGT = 900f;
    public float ambientTemp = 25f;

    [Header("=== Fuel ===")]
    [Tooltip("Fuel flow in kg/h")]
    public float currentFuelFlow = 0f;
    public float maxFuelFlow = 3500f;

    [Header("=== References ===")]
    [Tooltip("Rotation scripts on the turbine blades (auto-found if empty)")]
    public Rotation[] bladeRotators;

    [Tooltip("Maximum blade rotation speed (degrees/sec)")]
    public float maxBladeSpeed = 2000f;

    [Header("=== Audio ===")]
    [Tooltip("AudioSource for engine sound (auto-found if empty)")]
    public AudioSource engineAudio;

    [Tooltip("Minimum audio pitch at idle")]
    public float minPitch = 0.3f;

    [Tooltip("Maximum audio pitch at max RPM")]
    public float maxPitch = 2.0f;

    [Header("=== Vibration Effect ===")]
    [Tooltip("Apply subtle vibration to the model at high RPM")]
    public bool enableVibration = true;
    public float vibrationIntensity = 0.001f;

    // Internal state
    private float targetRPM;
    private Vector3 originalPosition;
    private bool isRunning = false;

    // Public properties for UI
    public float RPMPercent => currentRPM / maxRPM;
    public float ThrustPercent => currentThrust / maxThrust;
    public float EGTPercent => currentEGT / maxEGT;
    public float FuelFlowPercent => currentFuelFlow / maxFuelFlow;

    private void Start()
    {
        originalPosition = transform.localPosition;

        // Auto-find blade rotators if not assigned
        if (bladeRotators == null || bladeRotators.Length == 0)
        {
            bladeRotators = GetComponentsInChildren<Rotation>();
        }

        // Auto-find audio source if not assigned
        if (engineAudio == null)
        {
            engineAudio = GetComponentInChildren<AudioSource>();
            if (engineAudio == null)
            {
                engineAudio = gameObject.AddComponent<AudioSource>();
                engineAudio.loop = true;
                engineAudio.playOnAwake = false;
                // Try to find the jet sound clip
                AudioClip clip = Resources.Load<AudioClip>("Jet Plane");
                if (clip != null) engineAudio.clip = clip;
            }
        }

        StartEngine();

        // Auto-initialize AI Digital Twin & AR Maintenance System
        var dtSetup = GetComponent<DigitalTwin.TurbineDigitalTwinSetup>();
        if (dtSetup == null)
        {
            dtSetup = gameObject.AddComponent<DigitalTwin.TurbineDigitalTwinSetup>();
        }
        dtSetup.SetupDigitalTwinSystem();
    }

    /// <summary>
    /// Start the engine (begin idle)
    /// </summary>
    public void StartEngine()
    {
        isRunning = true;
        if (engineAudio != null && engineAudio.clip != null && !engineAudio.isPlaying)
        {
            engineAudio.volume = 0.1f;
            engineAudio.pitch = minPitch;
            engineAudio.Play();
        }
    }

    /// <summary>
    /// Shut down the engine
    /// </summary>
    public void StopEngine()
    {
        isRunning = false;
        throttle = 0f;
    }

    private void Update()
    {
        if (!isRunning)
        {
            // Spool down to zero
            currentRPM = Mathf.MoveTowards(currentRPM, 0f, spoolDownRate * Time.deltaTime);
        }
        else
        {
            // Calculate target RPM from throttle
            targetRPM = Mathf.Lerp(idleRPM, maxRPM, throttle);

            // Spool up/down towards target
            float rate = (targetRPM > currentRPM) ? spoolUpRate : spoolDownRate;
            currentRPM = Mathf.MoveTowards(currentRPM, targetRPM, rate * Time.deltaTime);
        }

        // Calculate derived values
        float rpmNormalized = currentRPM / maxRPM;

        // Thrust follows RPM with a quadratic curve (more realistic)
        currentThrust = maxThrust * (rpmNormalized * rpmNormalized);

        // EGT rises with throttle, peaks around 85% then stabilizes
        float egtCurve = Mathf.Sin(rpmNormalized * Mathf.PI * 0.6f);
        currentEGT = Mathf.Lerp(ambientTemp, maxEGT, egtCurve * rpmNormalized);

        // Fuel flow is roughly proportional to thrust
        currentFuelFlow = maxFuelFlow * rpmNormalized;

        // Drive blade rotation speed
        UpdateBladeRotation(rpmNormalized);

        // Drive audio
        UpdateAudio(rpmNormalized);

        // Vibration effect
        if (enableVibration && rpmNormalized > 0.3f)
        {
            float vibration = vibrationIntensity * rpmNormalized;
            Vector3 shake = new Vector3(
                Random.Range(-vibration, vibration),
                Random.Range(-vibration, vibration),
                Random.Range(-vibration, vibration)
            );
            transform.localPosition = originalPosition + shake;
        }
        else
        {
            transform.localPosition = originalPosition;
        }

        // Keyboard input for testing (Up/Down arrows, W/S keys, +/- keys)
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.KeypadPlus))
            throttle = Mathf.Clamp01(throttle + 0.6f * Time.deltaTime);
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.KeypadMinus))
            throttle = Mathf.Clamp01(throttle - 0.6f * Time.deltaTime);
    }

    private void UpdateBladeRotation(float rpmNormalized)
    {
        if (bladeRotators == null) return;

        foreach (var rotator in bladeRotators)
        {
            if (rotator != null)
            {
                // Scale the rotation vector magnitude by RPM
                float speed = maxBladeSpeed * rpmNormalized;
                rotator.RotationVector = rotator.RotationVector.normalized * speed;
            }
        }
    }

    private void UpdateAudio(float rpmNormalized)
    {
        if (engineAudio == null) return;

        if (currentRPM > 10f)
        {
            if (!engineAudio.isPlaying && engineAudio.clip != null)
                engineAudio.Play();

            // Pitch increases with RPM
            engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, rpmNormalized);

            // Volume increases with RPM but caps at 0.8
            engineAudio.volume = Mathf.Lerp(0.1f, 0.8f, rpmNormalized);
        }
        else
        {
            if (engineAudio.isPlaying)
                engineAudio.Stop();
        }
    }

    /// <summary>
    /// Set throttle from UI slider (0-1)
    /// </summary>
    public void SetThrottle(float value)
    {
        throttle = Mathf.Clamp01(value);
    }
}

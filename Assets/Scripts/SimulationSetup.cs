using UnityEngine;
using DigitalTwin;

/// <summary>
/// Auto-setup script: Creates the complete simulation scene at runtime.
/// Just drop this on any empty GameObject and press Play.
/// It finds the Jet Turbine prefab, instantiates it, sets up the camera,
/// adds all required components, and wires both Engine simulation AND
/// the AI Digital Twin with AR Maintenance Assistance.
/// </summary>
public class SimulationSetup : MonoBehaviour
{
    [Header("Setup Options")]
    [Tooltip("If checked, the turbine is placed in front of the camera for desktop testing")]
    public bool desktopMode = true;

    [Tooltip("Distance from camera to place the turbine")]
    public float placeDistance = 3f;

    [Tooltip("Scale of the turbine model")]
    public float modelScale = 1f;

    private void Awake()
    {
        SetupScene();
    }

    private void SetupScene()
    {
        Debug.Log("SimulationSetup: Setting up Jet Turbine & AI Digital Twin simulation...");

        // 1. Search the scene for any existing turbine
        GameObject existingTurbine = null;
        foreach (var go in FindObjectsByType<Transform>(FindObjectsInactive.Include))
        {
            if (go.name == "Jet Turbine" || go.name.Contains("JetTurbine") || go.name.Contains("Turbine"))
            {
                existingTurbine = go.gameObject;
                break;
            }
        }

        GameObject turbineInstance = existingTurbine;

        if (turbineInstance == null)
        {
            // Try loading from common paths
            string[] searchPaths = {
                "Assets/Jet Engine/Jet Turbine",
                "Jet Turbine",
                "Jet Engine/Jet Turbine"
            };

            foreach (string path in searchPaths)
            {
                GameObject prefab = Resources.Load<GameObject>(path);
                if (prefab != null)
                {
                    turbineInstance = Instantiate(prefab);
                    turbineInstance.name = "Jet Turbine";
                    break;
                }
            }
        }

        if (turbineInstance == null)
        {
            Debug.LogWarning("SimulationSetup: Could not find Jet Turbine. Creating placeholder cylinder.");
            turbineInstance = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            turbineInstance.name = "Turbine_Placeholder";
            turbineInstance.transform.rotation = Quaternion.Euler(0, 0, 90);
        }

        turbineInstance.SetActive(true);

        // 2. Position the turbine
        if (desktopMode)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                turbineInstance.transform.position = mainCam.transform.position + mainCam.transform.forward * placeDistance;
                turbineInstance.transform.localScale = Vector3.one * modelScale;
            }
        }

        // 3. Add EngineController if not present
        EngineController engineCtrl = turbineInstance.GetComponent<EngineController>();
        if (engineCtrl == null)
        {
            engineCtrl = turbineInstance.AddComponent<EngineController>();
        }

        // 4. Add AudioSource with the jet sound
        AudioSource audioSrc = turbineInstance.GetComponent<AudioSource>();
        if (audioSrc == null)
        {
            audioSrc = turbineInstance.AddComponent<AudioSource>();
            audioSrc.loop = true;
            audioSrc.playOnAwake = false;
            audioSrc.spatialBlend = 0.5f;
        }
        engineCtrl.engineAudio = audioSrc;

        // 5. Add ExhaustEffect
        if (turbineInstance.GetComponent<ExhaustEffect>() == null)
        {
            turbineInstance.AddComponent<ExhaustEffect>();
        }

        // 6. Setup Digital Twin Components on Turbine
        TurbineDigitalTwinSetup dtSetup = turbineInstance.GetComponent<TurbineDigitalTwinSetup>();
        if (dtSetup == null)
        {
            dtSetup = turbineInstance.AddComponent<TurbineDigitalTwinSetup>();
        }
        dtSetup.SetupDigitalTwinSystem();

        // 7. Add OrbitCamera for desktop viewing
        if (desktopMode)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                OrbitCamera orbit = mainCam.GetComponent<OrbitCamera>();
                if (orbit == null)
                {
                    orbit = mainCam.gameObject.AddComponent<OrbitCamera>();
                }
                orbit.target = turbineInstance.transform;
                orbit.distance = 4f;
            }
        }

        // 8. Improve lighting
        Light dirLight = Object.FindAnyObjectByType<Light>();
        if (dirLight != null)
        {
            dirLight.intensity = 1.5f;
            dirLight.color = new Color(1f, 0.95f, 0.9f);
            dirLight.shadows = LightShadows.Soft;
        }

        Debug.Log("SimulationSetup: Setup complete! AI Digital Twin & AR Maintenance active. Use â†‘â†“ or buttons.");
    }
}

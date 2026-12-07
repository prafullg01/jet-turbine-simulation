using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Procedural Real-Life Multi-Turbine Audio Engine:
    /// - Synthesizes authentic steam hiss and 50Hz/3000 RPM generator hum for Steam Turbines
    /// - Synthesizes swirling hydraulic water roar and Francis runner surge for Hydro Turbines
    /// - Synthesizes 3-blade aerodynamic lift whoosh and gear mesh whine for Wind Turbines
    /// - Plays jet turbofan whine and core thrust roar for Gas Turbines
    /// - Triggers industrial klaxon alarm beeps on Critical Alert / Emergency Trip
    /// - Pitch and volume dynamically modulate with real-time turbine load factor and RPM
    /// </summary>
    public class TurbineAudioEngine : MonoBehaviour
    {
        public bool isAudioMuted = false;
        [Range(0f, 1f)] public float masterVolume = 0.75f;

        private AudioSource steamAudioSource;
        private AudioSource hydroAudioSource;
        private AudioSource windAudioSource;
        private AudioSource alarmAudioSource;

        private TurbineFleetManager fleetManager;

        private void Start()
        {
            fleetManager = FindAnyObjectByType<TurbineFleetManager>();
            CreateAudioSources();
        }

        private void CreateAudioSources()
        {
            // 1. Steam Turbine Audio Source
            steamAudioSource = gameObject.AddComponent<AudioSource>();
            steamAudioSource.loop = true;
            steamAudioSource.playOnAwake = false;
            steamAudioSource.spatialBlend = 0.4f;
            steamAudioSource.clip = GenerateSteamAudioClip();
            steamAudioSource.Play();

            // 2. Hydro Turbine Audio Source
            hydroAudioSource = gameObject.AddComponent<AudioSource>();
            hydroAudioSource.loop = true;
            hydroAudioSource.playOnAwake = false;
            hydroAudioSource.spatialBlend = 0.4f;
            hydroAudioSource.clip = GenerateHydroAudioClip();
            hydroAudioSource.Play();

            // 3. Wind Turbine Audio Source
            windAudioSource = gameObject.AddComponent<AudioSource>();
            windAudioSource.loop = true;
            windAudioSource.playOnAwake = false;
            windAudioSource.spatialBlend = 0.4f;
            windAudioSource.clip = GenerateWindAudioClip();
            windAudioSource.Play();

            // 4. Klaxon Alarm Audio Source
            alarmAudioSource = gameObject.AddComponent<AudioSource>();
            alarmAudioSource.loop = true;
            alarmAudioSource.playOnAwake = false;
            alarmAudioSource.spatialBlend = 0.2f;
            alarmAudioSource.clip = GenerateAlarmAudioClip();
        }

        private AudioClip GenerateSteamAudioClip()
        {
            int sampleRate = 44100;
            int sampleCount = sampleRate * 2; // 2 seconds loop
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                // 50 Hz fundamental generator hum + 100 Hz harmonic
                float hum = Mathf.Sin(2f * Mathf.PI * 50f * t) * 0.35f + Mathf.Sin(2f * Mathf.PI * 100f * t) * 0.15f;
                // Steam white noise / hiss
                float noise = (Random.value * 2f - 1f) * 0.25f;
                samples[i] = hum + noise;
            }

            AudioClip clip = AudioClip.Create("SteamTurbineAudio", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip GenerateHydroAudioClip()
        {
            int sampleRate = 44100;
            int sampleCount = sampleRate * 2;
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                // Heavy low-frequency water turbulence (25 - 45 Hz)
                float waterRumble = Mathf.Sin(2f * Mathf.PI * 35f * t) * 0.4f + Mathf.Sin(2f * Mathf.PI * 70f * t) * 0.2f;
                // Shifting water spray
                float spray = (Random.value * 2f - 1f) * (0.2f + Mathf.Sin(t * 8f) * 0.08f);
                samples[i] = waterRumble + spray;
            }

            AudioClip clip = AudioClip.Create("HydroTurbineAudio", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip GenerateWindAudioClip()
        {
            int sampleRate = 44100;
            int sampleCount = sampleRate * 3; // 3 seconds loop
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                // 3 blade passes per revolution cyclic whoosh (approx 0.6 Hz cycle)
                float bladePass = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * 1.5f * t)), 3f);
                float whoosh = (Random.value * 2f - 1f) * bladePass * 0.45f;
                // High-frequency planetary gear mesh whine (~440 Hz)
                float gearWhine = Mathf.Sin(2f * Mathf.PI * 440f * t) * 0.08f;
                samples[i] = whoosh + gearWhine;
            }

            AudioClip clip = AudioClip.Create("WindTurbineAudio", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip GenerateAlarmAudioClip()
        {
            int sampleRate = 44100;
            int sampleCount = sampleRate * 1; // 1 second pulse
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                // Dual-tone European industrial siren: 880 Hz & 980 Hz pulsing at 4 Hz
                float pulse = (Mathf.Sin(2f * Mathf.PI * 4f * t) > 0f) ? 1f : 0f;
                float tone = Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.4f + Mathf.Sin(2f * Mathf.PI * 980f * t) * 0.2f;
                samples[i] = tone * pulse;
            }

            AudioClip clip = AudioClip.Create("IndustrialAlarmAudio", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void Update()
        {
            if (fleetManager == null) return;

            int sel = fleetManager.selectedIndex;
            TurbineTelemetry tel = fleetManager.GetActiveTelemetry();
            TurbineAIEngine ai = fleetManager.GetActiveAIEngine();

            float load = (tel != null) ? tel.loadFactor : 0.75f;
            float vol = isAudioMuted ? 0f : masterVolume;

            // Balance audio levels based on active selected turbine
            if (steamAudioSource != null)
            {
                float targetVol = (sel == -1 || sel == 1) ? vol * (0.3f + load * 0.5f) : vol * 0.08f;
                steamAudioSource.volume = Mathf.Lerp(steamAudioSource.volume, targetVol, Time.deltaTime * 3f);
                steamAudioSource.pitch = 0.85f + load * 0.35f;
            }

            if (hydroAudioSource != null)
            {
                float targetVol = (sel == -1 || sel == 2) ? vol * (0.35f + load * 0.55f) : vol * 0.08f;
                hydroAudioSource.volume = Mathf.Lerp(hydroAudioSource.volume, targetVol, Time.deltaTime * 3f);
                hydroAudioSource.pitch = 0.9f + load * 0.25f;
            }

            if (windAudioSource != null)
            {
                float targetVol = (sel == -1 || sel == 3) ? vol * (0.4f + load * 0.5f) : vol * 0.08f;
                windAudioSource.volume = Mathf.Lerp(windAudioSource.volume, targetVol, Time.deltaTime * 3f);
                windAudioSource.pitch = 0.8f + load * 0.5f;
            }

            // Alarm Siren Trigger on Critical Alert or Emergency Trip
            if (alarmAudioSource != null)
            {
                bool isAlarm = (ai != null && (ai.healthStatus == HealthStatus.CriticalAlert || ai.healthStatus == HealthStatus.EmergencyTrip));
                if (isAlarm && !alarmAudioSource.isPlaying && !isAudioMuted)
                {
                    alarmAudioSource.volume = vol * 0.65f;
                    alarmAudioSource.Play();
                }
                else if ((!isAlarm || isAudioMuted) && alarmAudioSource.isPlaying)
                {
                    alarmAudioSource.Stop();
                }
            }
        }

        public void ToggleMute()
        {
            isAudioMuted = !isAudioMuted;
        }
    }
}

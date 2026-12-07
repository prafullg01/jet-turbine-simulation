using System;
using UnityEngine;

namespace DigitalTwin
{
    public enum TurbineOperatingState
    {
        Standby,
        SynchronizedLoad,
        FullLoad,
        Degraded,
        EmergencyTrip
    }

    /// <summary>
    /// Simulates physics, thermodynamic, hydraulic, and aerodynamic sensor feeds
    /// for 4 distinct real-life turbine types:
    /// 1. Gas Turbine (Jet Turbofan / Aero-Derivative)
    /// 2. Industrial Steam Turbine (Supercritical Power Plant)
    /// 3. Hydroelectric Turbine (Francis Dam Runner)
    /// 4. Utility Wind Turbine (5MW Modern HAWT)
    /// </summary>
    public class TurbineTelemetry : MonoBehaviour
    {
        [Header("=== Real-Life Turbine Type ===")]
        public RealTurbineType turbineType = RealTurbineType.GasTurbine_JetAero;
        public string turbineName = "Aviation Gas Turbine (Turbofan)";
        public string unitIdentifier = "Unit 1 - Gas Turbine";

        [Header("=== Operating State ===")]
        public TurbineOperatingState operatingState = TurbineOperatingState.SynchronizedLoad;
        [Range(0f, 1f)] public float loadFactor = 0.75f;

        [Header("=== 1. Gas Turbine (Aero / Industrial Jet) Telemetry ===")]
        public float netThrustKN = 95.4f;
        public float turbineEntryTempTIT = 1380.0f; // Celsius
        public float compressorPressureRatio = 32.5f; // Bar ratio
        public float jetFuelFlowKgH = 2650.0f;
        public float n1FanRPM = 3200.0f;
        public float n2CoreRPM = 14200.0f;

        [Header("=== 2. Steam Turbine (Power Plant) Telemetry ===")]
        public float steamInletPressureBar = 168.5f;
        public float steamInletTempC = 552.0f;
        public float condenserVacuumMbar = 48.0f;
        public float steamMassFlowTh = 520.0f;
        public float shaftDiffExpansionMm = 1.65f;

        [Header("=== 3. Hydro Turbine (Francis Dam) Telemetry ===")]
        public float hydraulicHeadMeters = 152.0f;
        public float waterFlowRateM3s = 82.5f;
        public float wicketGateOpeningPct = 76.0f;
        public float hydroRunnerRPM = 375.0f;
        public float cavitationSigma = 0.045f;

        [Header("=== 4. Wind Turbine (5MW Utility HAWT) Telemetry ===")]
        public float ambientWindSpeedMs = 11.5f;
        public float bladePitchAngleDeg = 1.8f;
        public float lowSpeedRotorRPM = 12.4f;
        public float highSpeedGenRPM = 1364.0f;
        public float tipSpeedRatio = 7.8f;
        public float nacelleYawErrorDeg = 1.5f;
        public float gearboxOilTempC = 64.2f;

        [Header("=== Universal Mechanical & Output Telemetry ===")]
        public float powerOutputMW = 85.0f;
        public float maxRatedPower = 100.0f;
        public float shaftSpeedRPM = 3000.0f;
        public float bearing1TempC = 68.0f;
        public float bearing2TempC = 72.5f;
        public float bearing3TempC = 64.0f;
        public float vibrationRMS = 1.85f;
        public float shaftEccentricityMicrons = 16.5f;
        public float lubeOilPressureBar = 3.2f;

        // Aliases for compatibility
        public float turbineRPM => shaftSpeedRPM;
        public float steamFlowTonsPerHour => steamMassFlowTh;
        public float inletSteamPressureBar => steamInletPressureBar;
        public float inletSteamTempC => steamInletTempC;
        public float condenserBackpressureMbar => condenserVacuumMbar;

        [Header("=== Injected Fault Offsets ===")]
        public float faultVibrationOffset = 0f;
        public float faultBearing2TempOffset = 0f;
        public float faultEccentricityOffset = 0f;
        public float faultPressureDropOffset = 0f;
        public float faultEfficiencyLoss = 0f;

        private EngineController engineController;
        private Rotation[] childRotations;

        private void Awake()
        {
            engineController = GetComponent<EngineController>();
            if (engineController == null) engineController = GetComponentInParent<EngineController>();
            ConfigureTurbineTypeDefaults();
        }

        private void Start()
        {
            childRotations = GetComponentsInChildren<Rotation>(true);
        }

        public void ConfigureTurbineTypeDefaults()
        {
            switch (turbineType)
            {
                case RealTurbineType.GasTurbine_JetAero:
                    turbineName = "Gas Turbine (Jet Turbofan)";
                    maxRatedPower = 115.0f; // Net thrust or SHP equiv
                    break;

                case RealTurbineType.SteamTurbine_PowerPlant:
                    turbineName = "Industrial Steam Turbine";
                    maxRatedPower = 200.0f; // 200 MW
                    break;

                case RealTurbineType.HydroTurbine_Francis:
                    turbineName = "Hydroelectric Francis Turbine";
                    maxRatedPower = 120.0f; // 120 MW
                    break;

                case RealTurbineType.WindTurbine_HAWT:
                    turbineName = "5.0 MW Utility Wind Turbine";
                    maxRatedPower = 5.0f; // 5 MW
                    break;
            }
        }

        private void Update()
        {
            SimulateRealTurbinePhysics();
            UpdateVisualRotations();
        }

        private void UpdateVisualRotations()
        {
            if (childRotations == null || childRotations.Length == 0) return;

            float speedMul = (operatingState == TurbineOperatingState.EmergencyTrip) ? 0f : loadFactor;

            for (int i = 0; i < childRotations.Length; i++)
            {
                if (childRotations[i] == null) continue;

                switch (turbineType)
                {
                    case RealTurbineType.SteamTurbine_PowerPlant:
                        // High-speed supercritical turbine rotor shaft
                        childRotations[i].RotationVector = new Vector3(0, 600f * speedMul, 0);
                        break;

                    case RealTurbineType.HydroTurbine_Francis:
                        // Medium-speed vertical Francis runner shaft
                        childRotations[i].RotationVector = new Vector3(0, 360f * speedMul, 0);
                        break;

                    case RealTurbineType.WindTurbine_HAWT:
                        // Low-speed aerodynamic rotor hub rotation
                        childRotations[i].RotationVector = new Vector3(0, 0, -120f * speedMul);
                        break;
                }
            }
        }

        private void SimulateRealTurbinePhysics()
        {
            if (engineController != null)
            {
                loadFactor = Mathf.Clamp01(engineController.throttle);
            }

            float seed = (float)turbineType * 13.7f;
            float noise1 = (Mathf.PerlinNoise(Time.time * 2.5f + seed, 0.0f) - 0.5f) * 2f;
            float noise2 = (Mathf.PerlinNoise(0.0f, Time.time * 3.1f + seed) - 0.5f) * 2f;
            float noise3 = (Mathf.PerlinNoise(Time.time * 1.8f, Time.time * 1.8f + seed) - 0.5f) * 2f;

            switch (turbineType)
            {
                case RealTurbineType.GasTurbine_JetAero:
                    shaftSpeedRPM = Mathf.Lerp(2500f, 15000f, loadFactor);
                    n1FanRPM = Mathf.Lerp(800f, 3600f, loadFactor) + noise1 * 8f;
                    n2CoreRPM = shaftSpeedRPM + noise2 * 15f;
                    turbineEntryTempTIT = 750f + (loadFactor * 680f) + (faultBearing2TempOffset * 8f) + (noise1 * 4f);
                    compressorPressureRatio = 12f + (loadFactor * 22f) - (faultPressureDropOffset * 0.8f);
                    jetFuelFlowKgH = 600f + (loadFactor * 2800f);
                    netThrustKN = Mathf.Max(5f, (loadFactor * 125f * (1f - faultEfficiencyLoss)) + (noise2 * 0.6f));
                    powerOutputMW = netThrustKN * 0.85f; // Thrust power equivalent
                    vibrationRMS = 1.2f + (loadFactor * 1.1f) + faultVibrationOffset + (noise3 * 0.12f);
                    break;

                case RealTurbineType.SteamTurbine_PowerPlant:
                    shaftSpeedRPM = 3000f + (noise1 * 1.2f); // 50 Hz synchronous
                    steamInletPressureBar = 145f + (loadFactor * 28f) - faultPressureDropOffset + (noise3 * 0.4f);
                    steamInletTempC = 530f + (loadFactor * 25f) + (noise1 * 0.5f);
                    condenserVacuumMbar = 42f + (loadFactor * 12f) + (faultPressureDropOffset * 0.6f);
                    steamMassFlowTh = 80f + (loadFactor * 540f);
                    shaftDiffExpansionMm = 1.1f + (loadFactor * 0.9f) + (faultBearing2TempOffset * 0.03f);
                    powerOutputMW = Mathf.Max(0f, (loadFactor * 200f * (1f - faultEfficiencyLoss)) + (noise2 * 0.5f));
                    vibrationRMS = 1.3f + (loadFactor * 0.9f) + faultVibrationOffset + (noise3 * 0.15f);
                    break;

                case RealTurbineType.HydroTurbine_Francis:
                    shaftSpeedRPM = 375f + (noise1 * 0.4f); // Synchronous 16-pole runner
                    hydroRunnerRPM = shaftSpeedRPM;
                    wicketGateOpeningPct = Mathf.Clamp(loadFactor * 100f, 5f, 100f);
                    waterFlowRateM3s = (wicketGateOpeningPct / 100f) * 110f + (noise2 * 0.8f);
                    hydraulicHeadMeters = 155f - (waterFlowRateM3s * 0.08f) - (faultPressureDropOffset * 1.5f);
                    cavitationSigma = 0.038f + (1f - loadFactor) * 0.025f + (faultVibrationOffset > 3f ? 0.035f : 0f);
                    powerOutputMW = Mathf.Max(0f, ((waterFlowRateM3s * hydraulicHeadMeters * 9.81f * 0.91f) / 1000f) * (1f - faultEfficiencyLoss));
                    vibrationRMS = 1.1f + (loadFactor * 0.7f) + (cavitationSigma > 0.06f ? 2.5f : 0f) + faultVibrationOffset + (noise3 * 0.12f);
                    break;

                case RealTurbineType.WindTurbine_HAWT:
                    ambientWindSpeedMs = 4f + (loadFactor * 18f) + (noise1 * 0.4f);
                    bladePitchAngleDeg = (ambientWindSpeedMs > 12f) ? (ambientWindSpeedMs - 12f) * 2.8f : 1.2f;
                    lowSpeedRotorRPM = Mathf.Clamp(ambientWindSpeedMs * 1.15f, 6f, 16.5f) + (noise2 * 0.1f);
                    highSpeedGenRPM = lowSpeedRotorRPM * 110f; // 1:110 planetary gearbox
                    tipSpeedRatio = (lowSpeedRotorRPM * 0.1047f * 65f) / Mathf.Max(1f, ambientWindSpeedMs);
                    powerOutputMW = Mathf.Clamp((Mathf.Pow(ambientWindSpeedMs / 12f, 3f) * 5.0f * (1f - faultEfficiencyLoss)), 0f, 5.0f);
                    gearboxOilTempC = 52f + (powerOutputMW / 5.0f) * 24f + faultBearing2TempOffset + (noise1 * 0.4f);
                    vibrationRMS = 0.8f + (powerOutputMW / 5.0f) * 1.6f + faultVibrationOffset + (noise3 * 0.1f);
                    shaftSpeedRPM = highSpeedGenRPM;
                    break;
            }

            // Bearing temperatures scale with load and faults
            float baseB = 48f + (loadFactor * 22f);
            bearing1TempC = baseB + (noise1 * 0.3f);
            bearing2TempC = baseB + 5.0f + faultBearing2TempOffset + (noise2 * 0.4f);
            bearing3TempC = baseB + 1.5f + (noise3 * 0.3f);

            // Eccentricity & Oil Pressure
            shaftEccentricityMicrons = 12f + (loadFactor * 10f) + (faultVibrationOffset * 3.5f) + (noise2 * 0.4f);
            lubeOilPressureBar = 3.2f - (loadFactor * 0.2f) - (faultBearing2TempOffset > 20f ? 0.6f : 0f);

            // State Evaluation
            if (faultVibrationOffset > 5.5f || faultBearing2TempOffset > 32f)
                operatingState = TurbineOperatingState.EmergencyTrip;
            else if (faultVibrationOffset > 2.5f || faultBearing2TempOffset > 15f)
                operatingState = TurbineOperatingState.Degraded;
            else if (loadFactor > 0.85f)
                operatingState = TurbineOperatingState.FullLoad;
            else if (loadFactor > 0.08f)
                operatingState = TurbineOperatingState.SynchronizedLoad;
            else
                operatingState = TurbineOperatingState.Standby;
        }
    }
}

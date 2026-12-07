using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Interactive Fault Injection controller for testing and demonstrating
    /// the AI Digital Twin health diagnostics and AR maintenance assistance.
    /// Supports turbine-type-specific fault scenarios for all 4 real-life archetypes.
    /// </summary>
    public class TurbineFaultInjector : MonoBehaviour
    {
        public enum FaultScenario
        {
            None,
            BearingFailure,
            BladeImbalance,
            SteamSealLeakage
        }

        public FaultScenario activeScenario = FaultScenario.None;

        private TurbineTelemetry telemetry;

        private void Awake()
        {
            telemetry = GetComponent<TurbineTelemetry>();
            if (telemetry == null)
            {
                telemetry = FindAnyObjectByType<TurbineTelemetry>();
            }
        }

        public void ClearFaults()
        {
            activeScenario = FaultScenario.None;
            if (telemetry != null)
            {
                telemetry.faultVibrationOffset = 0f;
                telemetry.faultBearing2TempOffset = 0f;
                telemetry.faultEccentricityOffset = 0f;
                telemetry.faultPressureDropOffset = 0f;
                telemetry.faultEfficiencyLoss = 0f;
            }
            Debug.Log("[DigitalTwin] All faults cleared. Turbine restored to healthy nominal baseline.");
        }

        /// <summary>
        /// Fault 1: Thermal/Bearing failure — works differently per turbine type.
        /// Gas: Combustor TIT Overheat | Steam: Bearing Spallation | Hydro: Runner Cavitation | Wind: Gearbox Pitting
        /// </summary>
        public void InjectBearing2Failure()
        {
            activeScenario = FaultScenario.BearingFailure;
            if (telemetry == null) return;

            switch (telemetry.turbineType)
            {
                case RealTurbineType.GasTurbine_JetAero:
                    // TIT Overheat — pushes combustor and HPT beyond thermal limits
                    telemetry.faultVibrationOffset = 2.5f;
                    telemetry.faultBearing2TempOffset = 28.0f;   // Pushes TIT via correlation
                    telemetry.faultEccentricityOffset = 5.0f;
                    telemetry.faultPressureDropOffset = 0f;
                    telemetry.faultEfficiencyLoss = 0.10f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [GAS]: Combustor TIT Overheat — HPT blade thermal creep risk.");
                    break;

                case RealTurbineType.SteamTurbine_PowerPlant:
                    // Bearing Spallation — classic steam turbine tilting-pad failure
                    telemetry.faultVibrationOffset = 3.8f;
                    telemetry.faultBearing2TempOffset = 24.5f;
                    telemetry.faultEccentricityOffset = 8.0f;
                    telemetry.faultPressureDropOffset = 0f;
                    telemetry.faultEfficiencyLoss = 0.08f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [STEAM]: Bearing #2 Spallation & Lubricant Breakdown.");
                    break;

                case RealTurbineType.HydroTurbine_Francis:
                    // Runner Cavitation — micro-implosion pitting on runner blades
                    telemetry.faultVibrationOffset = 3.5f;
                    telemetry.faultBearing2TempOffset = 8.0f;
                    telemetry.faultEccentricityOffset = 4.0f;
                    telemetry.faultPressureDropOffset = 0f;
                    telemetry.faultEfficiencyLoss = 0.12f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [HYDRO]: Francis Runner Cavitation Pitting & Blade Erosion.");
                    break;

                case RealTurbineType.WindTurbine_HAWT:
                    // Gearbox Pitting — planetary bearing micropitting
                    telemetry.faultVibrationOffset = 3.2f;
                    telemetry.faultBearing2TempOffset = 20.0f;   // Pushes gearbox oil temp
                    telemetry.faultEccentricityOffset = 6.0f;
                    telemetry.faultPressureDropOffset = 0f;
                    telemetry.faultEfficiencyLoss = 0.15f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [WIND]: Planetary Gearbox Bearing Pitting & Micropitting.");
                    break;
            }
        }

        /// <summary>
        /// Fault 2: Mechanical imbalance — works differently per turbine type.
        /// Gas: Compressor Surge | Steam: Blade Dynamic Creep | Hydro: Wicket Gate Jam | Wind: Blade Delamination
        /// </summary>
        public void InjectBladeImbalance()
        {
            activeScenario = FaultScenario.BladeImbalance;
            if (telemetry == null) return;

            switch (telemetry.turbineType)
            {
                case RealTurbineType.GasTurbine_JetAero:
                    // Compressor Surge — pressure ratio collapse
                    telemetry.faultVibrationOffset = 4.0f;
                    telemetry.faultBearing2TempOffset = 6.0f;
                    telemetry.faultEccentricityOffset = 15.0f;
                    telemetry.faultPressureDropOffset = 12.0f;
                    telemetry.faultEfficiencyLoss = 0.18f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [GAS]: Compressor Surge — Pressure Ratio Collapse.");
                    break;

                case RealTurbineType.SteamTurbine_PowerPlant:
                    // Rotor Blade Dynamic Creep
                    telemetry.faultVibrationOffset = 4.6f;
                    telemetry.faultBearing2TempOffset = 6.0f;
                    telemetry.faultEccentricityOffset = 22.0f;
                    telemetry.faultPressureDropOffset = 2.0f;
                    telemetry.faultEfficiencyLoss = 0.12f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [STEAM]: Rotor Blade Dynamic Imbalance & Creep Deflection.");
                    break;

                case RealTurbineType.HydroTurbine_Francis:
                    // Wicket Gate Jam — hydraulic servo failure
                    telemetry.faultVibrationOffset = 2.0f;
                    telemetry.faultBearing2TempOffset = 4.0f;
                    telemetry.faultEccentricityOffset = 5.0f;
                    telemetry.faultPressureDropOffset = 15.0f;
                    telemetry.faultEfficiencyLoss = 0.20f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [HYDRO]: Wicket Gate Hydraulic Servo Jam.");
                    break;

                case RealTurbineType.WindTurbine_HAWT:
                    // Blade Delamination — composite failure
                    telemetry.faultVibrationOffset = 4.5f;
                    telemetry.faultBearing2TempOffset = 3.0f;
                    telemetry.faultEccentricityOffset = 20.0f;
                    telemetry.faultPressureDropOffset = 8.0f;
                    telemetry.faultEfficiencyLoss = 0.14f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [WIND]: Blade Composite Delamination & Aerodynamic Imbalance.");
                    break;
            }
        }

        /// <summary>
        /// Fault 3: Seal/Valve leak — works differently per turbine type.
        /// Gas: Fuel Nozzle Coking | Steam: Labyrinth Seal Bypass | Hydro: Draft Tube Surge | Wind: Pitch Drive Slip
        /// </summary>
        public void InjectSealLeakage()
        {
            activeScenario = FaultScenario.SteamSealLeakage;
            if (telemetry == null) return;

            switch (telemetry.turbineType)
            {
                case RealTurbineType.GasTurbine_JetAero:
                    // Fuel Nozzle Coking — uneven combustion
                    telemetry.faultVibrationOffset = 1.8f;
                    telemetry.faultBearing2TempOffset = 15.0f;   // Hot spots
                    telemetry.faultEccentricityOffset = 3.0f;
                    telemetry.faultPressureDropOffset = 6.0f;
                    telemetry.faultEfficiencyLoss = 0.16f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [GAS]: Fuel Nozzle Coking — Uneven Combustion & Hot Spots.");
                    break;

                case RealTurbineType.SteamTurbine_PowerPlant:
                    // Labyrinth Seal Bypass Leakage
                    telemetry.faultVibrationOffset = 1.1f;
                    telemetry.faultBearing2TempOffset = 4.0f;
                    telemetry.faultEccentricityOffset = 5.0f;
                    telemetry.faultPressureDropOffset = 18.5f;
                    telemetry.faultEfficiencyLoss = 0.22f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [STEAM]: Steam Labyrinth Seal Degradation & Bypass Leakage.");
                    break;

                case RealTurbineType.HydroTurbine_Francis:
                    // Draft Tube Surge — vortex instability
                    telemetry.faultVibrationOffset = 3.0f;
                    telemetry.faultBearing2TempOffset = 2.0f;
                    telemetry.faultEccentricityOffset = 12.0f;
                    telemetry.faultPressureDropOffset = 10.0f;
                    telemetry.faultEfficiencyLoss = 0.18f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [HYDRO]: Draft Tube Vortex Surge & Pressure Pulsations.");
                    break;

                case RealTurbineType.WindTurbine_HAWT:
                    // Pitch Drive Slip — blade pitch control failure
                    telemetry.faultVibrationOffset = 2.5f;
                    telemetry.faultBearing2TempOffset = 5.0f;
                    telemetry.faultEccentricityOffset = 8.0f;
                    telemetry.faultPressureDropOffset = 10.0f;
                    telemetry.faultEfficiencyLoss = 0.20f;
                    Debug.Log("[DigitalTwin] FAULT INJECTED [WIND]: Blade Pitch Drive Slip — Power Derating Active.");
                    break;
            }
        }
    }
}

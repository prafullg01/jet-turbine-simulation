using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Central Fleet Manager for 4 Distinct Real-Life Turbine Systems:
    /// 1. Gas Turbine (Jet Turbofan / Aero-Derivative)
    /// 2. Industrial Steam Turbine (Supercritical Power Plant)
    /// 3. Hydroelectric Turbine (Francis Dam Runner)
    /// 4. Utility Wind Turbine (5.0 MW Clean Energy HAWT)
    /// Provides real-time fleet aggregation, cinematic camera focus, and independent health monitoring.
    /// </summary>
    public class TurbineFleetManager : MonoBehaviour
    {
        [Header("=== 4 Real-Life Turbine Units ===")]
        public List<GameObject> turbineUnits = new List<GameObject>();
        public List<TurbineTelemetry> telemetries = new List<TurbineTelemetry>();
        public List<TurbineAIEngine> aiEngines = new List<TurbineAIEngine>();
        public List<TurbineFaultInjector> faultInjectors = new List<TurbineFaultInjector>();
        public List<ARMaintenanceAssistant> maintenanceAssistants = new List<ARMaintenanceAssistant>();

        [Header("=== Advanced Feature Systems ===")]
        public TurbineCutawayController cutawayController;
        public TurbineThermalVision thermalVision;
        public TurbineVFXManager vfxManager;
        public TurbineAudioEngine audioEngine;
        public TurbineFlowAnimator flowAnimator;

        [Header("=== Active Selection ===")]
        [Tooltip("-1 = All 4 Turbines (Fleet Overview), 0 = Gas, 1 = Steam, 2 = Hydro, 3 = Wind")]
        public int selectedIndex = -1;

        [Header("=== Fleet Aggregated Telemetry ===")]
        public float totalFleetPowerMW = 0f;
        public float totalFleetCapacityMW = 440f;
        public float averageFleetHealth = 98f;
        public int activeAlertsCount = 0;

        private Transform fleetCenterTransform;
        private OrbitCamera orbitCamera;
        private TurbineDigitalTwinUI digitalTwinUI;

        private void Awake()
        {
            SetupFleet();
        }

        private void Start()
        {
            orbitCamera = FindAnyObjectByType<OrbitCamera>();
            digitalTwinUI = FindAnyObjectByType<TurbineDigitalTwinUI>();

            // Start in Fleet Overview so all 4 real-life turbines are visible
            SelectTurbine(-1);
        }

        public void SetupFleet()
        {
            GameObject centerObj = GameObject.Find("Fleet_Center_Pivot");
            if (centerObj == null)
            {
                centerObj = new GameObject("Fleet_Center_Pivot");
                centerObj.transform.position = new Vector3(0f, 0f, 4.2f);
            }
            fleetCenterTransform = centerObj.transform;

            // Load shared metallic materials
            Material bodyMat = Resources.Load<Material>("Assets/Jet Engine/materials/metal_darker_2");
            Material accentMat = Resources.Load<Material>("Assets/Jet Engine/materials/metal_brighter_4");

            // Find existing Jet Turbine in scene for Unit 1
            GameObject jetTurbine = null;
            EngineController ec = FindAnyObjectByType<EngineController>();
            if (ec != null) jetTurbine = ec.gameObject;

            if (jetTurbine == null)
            {
                var all = FindObjectsByType<Transform>(FindObjectsInactive.Include);
                foreach (var t in all)
                {
                    if (t.name.Contains("Turbine") && !t.name.Contains("Assembly"))
                    {
                        jetTurbine = t.gameObject;
                        break;
                    }
                }
            }

            turbineUnits.Clear();
            telemetries.Clear();
            aiEngines.Clear();
            faultInjectors.Clear();
            maintenanceAssistants.Clear();

            // 1. Gas Turbine (Jet Turbofan) at X = -4.5
            if (jetTurbine != null)
            {
                jetTurbine.name = "Unit1_Gas_Turbine";
                jetTurbine.transform.position = new Vector3(-4.5f, 0f, 4f);
                jetTurbine.transform.rotation = Quaternion.Euler(0, -90f, 0);
                ConfigureTurbineUnit(jetTurbine, 0, RealTurbineType.GasTurbine_JetAero, "Gas Turbine (Jet Turbofan)");
                turbineUnits.Add(jetTurbine);
            }

            // 2. Industrial Steam Turbine at X = -1.5
            GameObject steamTurbine = GameObject.Find("Unit2_Steam_Turbine");
            if (steamTurbine == null)
            {
                steamTurbine = RealTurbineModelGenerator.BuildSteamTurbine(null, new Vector3(-1.5f, 0f, 4f), bodyMat, accentMat);
                steamTurbine.name = "Unit2_Steam_Turbine";
            }
            ConfigureTurbineUnit(steamTurbine, 1, RealTurbineType.SteamTurbine_PowerPlant, "Industrial Steam Turbine");
            turbineUnits.Add(steamTurbine);

            // 3. Hydroelectric Turbine (Francis Runner) at X = +1.5
            GameObject hydroTurbine = GameObject.Find("Unit3_Hydro_Turbine");
            if (hydroTurbine == null)
            {
                hydroTurbine = RealTurbineModelGenerator.BuildHydroTurbine(null, new Vector3(1.5f, 0f, 4f), bodyMat, accentMat);
                hydroTurbine.name = "Unit3_Hydro_Turbine";
            }
            ConfigureTurbineUnit(hydroTurbine, 2, RealTurbineType.HydroTurbine_Francis, "Hydroelectric Turbine (Francis)");
            turbineUnits.Add(hydroTurbine);

            // 4. Utility Wind Turbine (5.0 MW HAWT) at X = +4.5
            GameObject windTurbine = GameObject.Find("Unit4_Wind_Turbine");
            if (windTurbine == null)
            {
                windTurbine = RealTurbineModelGenerator.BuildWindTurbine(null, new Vector3(4.5f, 0f, 4f), bodyMat, accentMat);
                windTurbine.name = "Unit4_Wind_Turbine";
            }
            ConfigureTurbineUnit(windTurbine, 3, RealTurbineType.WindTurbine_HAWT, "5.0 MW Utility Wind Turbine");
            turbineUnits.Add(windTurbine);

            // Wire advanced feature systems onto GameManager
            GameObject gmObj = this.gameObject;

            cutawayController = gmObj.GetComponent<TurbineCutawayController>();
            if (cutawayController == null) cutawayController = gmObj.AddComponent<TurbineCutawayController>();

            thermalVision = gmObj.GetComponent<TurbineThermalVision>();
            if (thermalVision == null) thermalVision = gmObj.AddComponent<TurbineThermalVision>();

            vfxManager = gmObj.GetComponent<TurbineVFXManager>();
            if (vfxManager == null) vfxManager = gmObj.AddComponent<TurbineVFXManager>();

            audioEngine = gmObj.GetComponent<TurbineAudioEngine>();
            if (audioEngine == null) audioEngine = gmObj.AddComponent<TurbineAudioEngine>();

            flowAnimator = gmObj.GetComponent<TurbineFlowAnimator>();
            if (flowAnimator == null) flowAnimator = gmObj.AddComponent<TurbineFlowAnimator>();

            Debug.Log("[TurbineFleetManager] 4 Real-Life Turbines + Advanced Features (Cutaway, Thermal, VFX, Audio, Flow) initialized!");
        }

        private void ConfigureTurbineUnit(GameObject unit, int index, RealTurbineType type, string name)
        {
            unit.SetActive(true);

            // 1. Engine Controller (Only for Jet Turbine)
            if (index == 0)
            {
                EngineController ctrl = unit.GetComponent<EngineController>();
                if (ctrl == null) ctrl = unit.AddComponent<EngineController>();
                ctrl.throttle = 0.75f;
            }

            // 2. Telemetry
            TurbineTelemetry tel = unit.GetComponent<TurbineTelemetry>();
            if (tel == null) tel = unit.AddComponent<TurbineTelemetry>();
            tel.turbineType = type;
            tel.turbineName = name;
            tel.unitIdentifier = $"Unit {index + 1} - {name}";
            tel.ConfigureTurbineTypeDefaults();
            if (!telemetries.Contains(tel)) telemetries.Add(tel);

            // 3. AI Diagnostics Engine
            TurbineAIEngine ai = unit.GetComponent<TurbineAIEngine>();
            if (ai == null) ai = unit.AddComponent<TurbineAIEngine>();
            if (!aiEngines.Contains(ai)) aiEngines.Add(ai);

            // 4. Fault Injector
            TurbineFaultInjector fi = unit.GetComponent<TurbineFaultInjector>();
            if (fi == null) fi = unit.AddComponent<TurbineFaultInjector>();
            if (!faultInjectors.Contains(fi)) faultInjectors.Add(fi);

            // 5. AR Maintenance Assistant & Step-by-Step SOP
            ARMaintenanceAssistant asst = unit.GetComponent<ARMaintenanceAssistant>();
            if (asst == null) asst = unit.AddComponent<ARMaintenanceAssistant>();
            asst.InitializeProcedureForTurbineType();
            if (!maintenanceAssistants.Contains(asst)) maintenanceAssistants.Add(asst);

            // 6. 3D Spatial AR Hotspots with Educational Knowledge
            TurbineDigitalTwinSetup.SetupSpatialHotspots(unit, type);

            // 7. 3D Floating Billboard Status Tag
            TurbineBillboardTag tag = unit.GetComponentInChildren<TurbineBillboardTag>();
            if (tag == null)
            {
                GameObject tagObj = new GameObject("BillboardTagAnchor");
                tagObj.transform.SetParent(unit.transform, false);
                tag = tagObj.AddComponent<TurbineBillboardTag>();
            }
            tag.turbineIndex = index;
            tag.telemetry = tel;
            tag.aiEngine = ai;
        }

        private void Update()
        {
            AggregateFleetData();
        }

        private void AggregateFleetData()
        {
            float pSum = 0f;
            float hSum = 0f;
            int alerts = 0;

            for (int i = 0; i < telemetries.Count; i++)
            {
                if (telemetries[i] != null) pSum += telemetries[i].powerOutputMW;
                if (i < aiEngines.Count && aiEngines[i] != null)
                {
                    hSum += aiEngines[i].overallHealthIndex;
                    if (aiEngines[i].healthStatus == HealthStatus.CriticalAlert ||
                        aiEngines[i].healthStatus == HealthStatus.EmergencyTrip ||
                        aiEngines[i].healthStatus == HealthStatus.Advisory)
                    {
                        alerts++;
                    }
                }
            }

            totalFleetPowerMW = pSum;
            averageFleetHealth = (aiEngines.Count > 0) ? (hSum / aiEngines.Count) : 100f;
            activeAlertsCount = alerts;
        }

        /// <summary>
        /// Selects a turbine (0 = Gas, 1 = Steam, 2 = Hydro, 3 = Wind) or -1 for All 4 Turbines.
        /// </summary>
        public void SelectTurbine(int index)
        {
            selectedIndex = index;

            if (orbitCamera == null) orbitCamera = FindAnyObjectByType<OrbitCamera>();
            if (digitalTwinUI == null) digitalTwinUI = FindAnyObjectByType<TurbineDigitalTwinUI>();

            if (index == -1)
            {
                // Overview of all 4 turbines
                if (orbitCamera != null && fleetCenterTransform != null)
                {
                    orbitCamera.FocusOn(fleetCenterTransform, 14.5f);
                }
            }
            else if (index >= 0 && index < turbineUnits.Count)
            {
                // Focus camera on selected turbine
                if (orbitCamera != null)
                {
                    float dist = (index == 3) ? 4.8f : 3.8f; // Wind turbine is slightly taller
                    orbitCamera.FocusOn(turbineUnits[index].transform, dist);
                }
            }

            if (digitalTwinUI != null)
            {
                digitalTwinUI.OnTurbineSelectionChanged(index);
            }
        }

        public TurbineTelemetry GetActiveTelemetry()
        {
            if (selectedIndex >= 0 && selectedIndex < telemetries.Count)
                return telemetries[selectedIndex];
            return (telemetries.Count > 0) ? telemetries[0] : null;
        }

        public TurbineAIEngine GetActiveAIEngine()
        {
            if (selectedIndex >= 0 && selectedIndex < aiEngines.Count)
                return aiEngines[selectedIndex];
            return (aiEngines.Count > 0) ? aiEngines[0] : null;
        }

        public TurbineFaultInjector GetActiveFaultInjector()
        {
            if (selectedIndex >= 0 && selectedIndex < faultInjectors.Count)
                return faultInjectors[selectedIndex];
            return (faultInjectors.Count > 0) ? faultInjectors[0] : null;
        }

        public EngineController GetActiveEngineController()
        {
            if (selectedIndex >= 0 && selectedIndex < turbineUnits.Count)
                return turbineUnits[selectedIndex].GetComponent<EngineController>();
            return (turbineUnits.Count > 0) ? turbineUnits[0].GetComponent<EngineController>() : null;
        }

        public ARMaintenanceAssistant GetActiveMaintenanceAssistant()
        {
            if (selectedIndex >= 0 && selectedIndex < maintenanceAssistants.Count)
                return maintenanceAssistants[selectedIndex];
            return (maintenanceAssistants.Count > 0) ? maintenanceAssistants[0] : null;
        }
    }
}

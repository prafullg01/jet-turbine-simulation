using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Master Setup Component that auto-wires all Digital Twin, AI Health Monitoring,
    /// 4-Turbine Power Island Fleet, and AR Maintenance hotspots onto every turbine type at runtime.
    /// Creates per-turbine-type AR hotspots with educational knowledge for all parts.
    /// </summary>
    public class TurbineDigitalTwinSetup : MonoBehaviour
    {
        private void Awake()
        {
            SetupDigitalTwinSystem();
        }

        public void SetupDigitalTwinSystem()
        {
            GameObject turbine = this.gameObject;

            // 1. Ensure Telemetry
            TurbineTelemetry tel = turbine.GetComponent<TurbineTelemetry>();
            if (tel == null)
            {
                tel = turbine.AddComponent<TurbineTelemetry>();
            }

            // 2. Ensure AI Anomaly Engine
            if (turbine.GetComponent<TurbineAIEngine>() == null)
            {
                turbine.AddComponent<TurbineAIEngine>();
            }

            // 3. Ensure Fault Injector
            if (turbine.GetComponent<TurbineFaultInjector>() == null)
            {
                turbine.AddComponent<TurbineFaultInjector>();
            }

            // 4. Ensure AR Maintenance Assistant
            if (turbine.GetComponent<ARMaintenanceAssistant>() == null)
            {
                turbine.AddComponent<ARMaintenanceAssistant>();
            }

            // 5. Create type-specific AR Hotspots based on turbine type
            SetupSpatialHotspots(turbine, tel.turbineType);

            // 6. Ensure GameManager & Multi-Turbine Fleet Manager
            GameObject gm = GameObject.Find("GameManager");
            if (gm == null) gm = new GameObject("GameManager");

            TurbineFleetManager fleet = gm.GetComponent<TurbineFleetManager>();
            if (fleet == null)
            {
                fleet = gm.AddComponent<TurbineFleetManager>();
            }
            fleet.SetupFleet();

            // 7. Ensure UI on GameManager
            if (gm.GetComponent<TurbineDigitalTwinUI>() == null)
            {
                gm.AddComponent<TurbineDigitalTwinUI>();
            }

            // 8. Advanced Feature Systems
            if (gm.GetComponent<TurbineCutawayController>() == null)
                gm.AddComponent<TurbineCutawayController>();
            if (gm.GetComponent<TurbineThermalVision>() == null)
                gm.AddComponent<TurbineThermalVision>();
            if (gm.GetComponent<TurbineVFXManager>() == null)
                gm.AddComponent<TurbineVFXManager>();
            if (gm.GetComponent<TurbineAudioEngine>() == null)
                gm.AddComponent<TurbineAudioEngine>();
            if (gm.GetComponent<TurbineFlowAnimator>() == null)
                gm.AddComponent<TurbineFlowAnimator>();

            if (gm.GetComponent<ARTurbinePlacement>() == null)
            {
                ARTurbinePlacement placement = gm.AddComponent<ARTurbinePlacement>();
                placement.turbineObject = turbine;
            }

            if (gm.GetComponent<EnsureEventSystem>() == null)
            {
                gm.AddComponent<EnsureEventSystem>();
            }

            // Hide the old blurry bottom buttons canvas (PISTONS, TUBES, FLAPS, etc.)
            HideLegacyCanvas();

            Debug.Log("[DigitalTwin] Full Multi-Turbine Fleet & AI Digital Twin System initialized successfully!");
        }

        private void HideLegacyCanvas()
        {
            // Try to hide old Canvas objects - run deferred to catch late-created canvases
            Canvas[] allCanvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Canvas c in allCanvases)
            {
                if (c.gameObject.name == "Canvas" || c.gameObject.name == "EngineHUD_Canvas")
                {
                    // Don't hide our own DigitalTwin_Canvas
                    if (!c.gameObject.name.Contains("DigitalTwin"))
                    {
                        c.gameObject.SetActive(false);
                    }
                }
            }
        }

        /// <summary>
        /// Creates 5 AR hotspots with educational knowledge based on turbine type.
        /// Each hotspot has a glowing 3D beacon with live telemetry and part descriptions.
        /// </summary>
        public static void SetupSpatialHotspots(GameObject turbine, RealTurbineType turbineType)
        {
            Transform hotspotsRoot = turbine.transform.Find("AR_Hotspots");
            if (hotspotsRoot != null) return; // Already setup

            GameObject root = new GameObject("AR_Hotspots");
            root.transform.SetParent(turbine.transform, false);

            switch (turbineType)
            {
                case RealTurbineType.SteamTurbine_PowerPlant:
                    CreateHotspot(root.transform, "Inlet Valve & Governor", ComponentSubsystem.InletSteamValve,
                        new Vector3(0f, 0.45f, 1.3f),
                        "Main steam inlet manifold and electro-hydraulic governor control valves. Regulates superheated steam flow from boiler to HP cylinder at 168 Bar / 550°C. Forged CrMoV alloy body with stellite-faced seats.");

                    CreateHotspot(root.transform, "Front Journal Bearing #1", ComponentSubsystem.FrontJournalBearing1,
                        new Vector3(0f, 0.35f, 0.8f),
                        "Front high-pressure journal bearing with dual proximity probe vibration sensors. Sleeve or tilting-pad design carrying radial rotor load. Max temp: 82°C alarm, 90°C trip.");

                    CreateHotspot(root.transform, "High-Pressure Rotor Blades", ComponentSubsystem.HighPressureRotorBlades,
                        new Vector3(0f, 0.25f, 0.1f),
                        "Bladed impulse-reaction rotor discs (Inconel 718). Subject to thermal fatigue, dynamic blade creep at 540°C+. Borescope inspection through access ports. Shroud clearance: 1.85-2.30mm nominal.");

                    CreateHotspot(root.transform, "Thrust Bearing #2", ComponentSubsystem.ThrustBearing2,
                        new Vector3(0f, 0.35f, -0.6f),
                        "Hydrodynamic tilting-pad thrust bearing with embedded RTD temperature probes. Babbitt-lined pads on hardened steel collar. Oil film clearance: 0.12-0.18mm nominal.");

                    CreateHotspot(root.transform, "Exhaust Diffuser & LP Casing", ComponentSubsystem.ExhaustDiffuser,
                        new Vector3(0f, 0.2f, -1.3f),
                        "Low-pressure steam exhaust transition duct leading to surface condenser. Recovers kinetic energy from LP exhaust. Tube bundle cooled by circulating water at 48 mbar vacuum.");
                    break;

                case RealTurbineType.GasTurbine_JetAero:
                    CreateHotspot(root.transform, "Fan Blade Assembly", ComponentSubsystem.GasFanBlades,
                        new Vector3(0f, 0.2f, 1.4f),
                        "Titanium (Ti-6Al-4V) wide-chord fan blade assembly. 24-36 hollow blades producing 80% of total thrust via bypass air. High bypass ratio (5:1 to 12:1). Vulnerable to bird strike FOD and leading-edge erosion.");

                    CreateHotspot(root.transform, "Annular Combustion Chamber", ComponentSubsystem.GasCombustionChamber,
                        new Vector3(0f, 0.35f, 0.5f),
                        "Annular combustor with 20-30 dual-orifice fuel nozzles. Burns Jet-A fuel at ~2000°C primary zone, diluted to 1350-1400°C TIT. Hastelloy X liner with thermal barrier coating (TBC). Lean-premixed low-NOx design.");

                    CreateHotspot(root.transform, "High-Pressure Turbine (HPT)", ComponentSubsystem.GasHPTurbine,
                        new Vector3(0f, 0.2f, 0.0f),
                        "Single-crystal CMSX-4 nickel superalloy HPT blading with 500+ laser-drilled film cooling holes. Drives HP compressor spool. Blade metal ~1050°C, gas path ~1400°C. 150µm ceramic TBC protection.");

                    CreateHotspot(root.transform, "Low-Pressure Turbine (LPT)", ComponentSubsystem.GasLPTurbine,
                        new Vector3(0f, 0.2f, -0.6f),
                        "Multi-stage LPT (4-7 stages) driving the front fan via LP shaft. Directionally-solidified Ni-alloy blading. Progressively larger blade heights toward exhaust for maximum energy extraction.");

                    CreateHotspot(root.transform, "Exhaust Nozzle & Mixer", ComponentSubsystem.GasExhaustNozzle,
                        new Vector3(0f, 0.15f, -1.3f),
                        "Variable geometry convergent exhaust nozzle with chevron noise-reduction. Inconel 625 construction. Mixer nozzle blends hot core gas with cool bypass air to generate net thrust and reduce jet noise.");
                    break;

                case RealTurbineType.HydroTurbine_Francis:
                    CreateHotspot(root.transform, "Spiral Scroll Case", ComponentSubsystem.HydroScrollCase,
                        new Vector3(0.9f, 0.1f, 0f),
                        "Welded structural steel spiral volute, embedded in dam concrete. Decreasing cross-section distributes water evenly (6-12m diameter). Converts head pressure to tangential velocity directed at wicket gates.");

                    CreateHotspot(root.transform, "Penstock Water Inlet", ComponentSubsystem.HydroPenstock,
                        new Vector3(-1.1f, 0.1f, 0f),
                        "High-pressure steel penstock pipe (2-6m diameter) delivering water from reservoir. Withstands full static head + water hammer transients. Emergency closure via butterfly or spherical valve.");

                    CreateHotspot(root.transform, "Wicket Gate Ring", ComponentSubsystem.HydroWicketGates,
                        new Vector3(0.5f, 0.35f, 0.5f),
                        "16-24 cast stainless steel airfoil vanes on individual trunnion bearings. Hydraulic servo actuation via shift ring linkage. Controls power output by varying water admission angle and flow rate.");

                    CreateHotspot(root.transform, "Francis Runner", ComponentSubsystem.HydroFrancisRunner,
                        new Vector3(0f, -0.2f, 0f),
                        "13Cr-4Ni CA6NM martensitic stainless steel runner with 12-17 fixed 3D curved hydrofoil blades. Radial-inflow to axial-outflow reaction design. Up to 94% efficiency. Head range: 40-600m.");

                    CreateHotspot(root.transform, "Generator Dome", ComponentSubsystem.HydroGeneratorDome,
                        new Vector3(0f, 1.0f, 0f),
                        "Salient-pole synchronous generator (16 poles for 375 RPM @ 50 Hz). Copper field windings, forced-air cooled stator. 500-2000 tonnes for large units. Thrust bearing carries full rotor weight.");
                    break;

                case RealTurbineType.WindTurbine_HAWT:
                    CreateHotspot(root.transform, "Tower Base & Foundation", ComponentSubsystem.WindTowerBase,
                        new Vector3(0f, -0.5f, 0f),
                        "Conical welded steel tower sections (3-5 segments, 80-120m height). Gravity base foundation (onshore) or monopile/jacket (offshore). Bolted at flanges. Failure risk: flange bolt fatigue, foundation scour.");

                    CreateHotspot(root.transform, "Nacelle Housing", ComponentSubsystem.WindNacelle,
                        new Vector3(0f, 1.55f, -0.5f),
                        "Enclosed housing containing planetary gearbox, DFIG/PMG generator, 4-8 yaw motors with ring gear, hydraulic pitch system, cooling heat exchangers, and control systems. Cable twist counter prevents winding.");

                    CreateHotspot(root.transform, "Rotor Hub & Spinner", ComponentSubsystem.WindRotorHub,
                        new Vector3(0f, 1.55f, 0.5f),
                        "Spheroidal graphite cast iron (GGG-40) hub with 3 blade bolt circles. Houses individual electric/hydraulic blade pitch actuators (0-90°). Battery-backed emergency pitch-to-feather safety system.");

                    CreateHotspot(root.transform, "Composite Aerofoil Blades", ComponentSubsystem.WindBlades,
                        new Vector3(0f, 2.5f, 0.5f),
                        "60-80m GFRP/carbon-fiber spar cap blades (120-160m rotor diameter). Twisted/tapered airfoil profiles. Tip speed up to 90 m/s. Lightning receptors. Failure: leading-edge erosion, delamination, bond failure.");

                    CreateHotspot(root.transform, "Planetary Gearbox", ComponentSubsystem.WindGearbox,
                        new Vector3(0f, 1.55f, -0.1f),
                        "1:110 ratio speed-up gearbox: 1 planetary stage + 2 helical parallel stages. Forced-circulation synthetic gear oil with filtration. 15-20 tonnes. Metal particle sensor, vibration accelerometers, oil condition monitoring.");
                    break;
            }
        }

        private static void CreateHotspot(Transform parent, string name, ComponentSubsystem sub, Vector3 localPos, string desc)
        {
            GameObject hsObj = new GameObject("Hotspot_" + name);
            hsObj.transform.SetParent(parent, false);
            hsObj.transform.localPosition = localPos;

            ARMaintenanceHotspot hs = hsObj.AddComponent<ARMaintenanceHotspot>();
            hs.componentName = name;
            hs.subsystem = sub;
            hs.componentDescription = desc;
        }
    }
}

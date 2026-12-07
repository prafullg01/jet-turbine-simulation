using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwin
{
    [System.Serializable]
    public class MaintenanceStep
    {
        public string stepTitle;
        public string targetSubsystem;
        [TextArea(2, 4)]
        public string instructionText;
        public string safetyNotice;
        public string requiredTools;
        public Vector3 targetLocalPosition;
    }

    /// <summary>
    /// Step-by-Step AR Guided Maintenance Assistant for all 4 Real-Life Turbine Types.
    /// Provides spatial 3D inspection guidance, Standard Operating Procedures (SOP),
    /// Lockout/Tagout (LOTO) safety checks, and step tracking for field technicians.
    /// Automatically loads the correct SOP based on the turbine type.
    /// </summary>
    public class ARMaintenanceAssistant : MonoBehaviour
    {
        public bool isMaintenanceModeActive = false;
        public int currentStepIndex = 0;

        public List<MaintenanceStep> procedureSteps = new List<MaintenanceStep>();

        // 3D Visual Hologram Guide Indicator
        private GameObject guidePointerObj;
        private Light guidePointerLight;
        private TurbineTelemetry telemetry;

        private void Awake()
        {
            telemetry = GetComponent<TurbineTelemetry>();
            InitializeProcedureForTurbineType();
        }

        private void Start()
        {
            CreateGuidePointer();
            UpdateGuidePointerVisual();
        }

        /// <summary>
        /// Loads the correct maintenance SOP based on the turbine type attached to this GameObject.
        /// </summary>
        public void InitializeProcedureForTurbineType()
        {
            if (telemetry == null) telemetry = GetComponent<TurbineTelemetry>();

            RealTurbineType turbineType = (telemetry != null) ? telemetry.turbineType : RealTurbineType.SteamTurbine_PowerPlant;
            procedureSteps.Clear();

            switch (turbineType)
            {
                case RealTurbineType.SteamTurbine_PowerPlant:
                    InitializeSteamTurbineProcedure();
                    break;
                case RealTurbineType.GasTurbine_JetAero:
                    InitializeGasTurbineProcedure();
                    break;
                case RealTurbineType.HydroTurbine_Francis:
                    InitializeHydroTurbineProcedure();
                    break;
                case RealTurbineType.WindTurbine_HAWT:
                    InitializeWindTurbineProcedure();
                    break;
            }

            currentStepIndex = 0;
        }

        // ==================== STEAM TURBINE SOP ====================
        private void InitializeSteamTurbineProcedure()
        {
            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "1. Safety Lockout / Tagout (LOTO) & Thermal Decay",
                targetSubsystem = "Inlet Steam Valve",
                instructionText = "Isolate Main Steam Stop Valve (MSV) and Governor Control Valves. Confirm zero steam pressure (< 0.5 Bar) and casing metal temperature decay below 50°C before breaching containment.",
                safetyNotice = "CRITICAL: Live supercritical steam hazard (540°C / 160 Bar). Apply dual mechanical padlocks and verify depressurization.",
                requiredTools = "LOTO Padlock Kit, Thermal Infrared Pyrometer, Calibrated Pressure Gauge",
                targetLocalPosition = new Vector3(0f, 0.4f, 1.2f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "2. Upper Casing Unbolting & Hydraulic Tensioning",
                targetSubsystem = "High Pressure Casing",
                instructionText = "Attach hydraulic bolt tensioners to casing parting plane studs. Loosen bolts in cross-diagonal sequence from center outwards to prevent upper casing warp.",
                safetyNotice = "Ensure overhead crane rigging capacity exceeds 12 metric tonnes.",
                requiredTools = "Hydraulic Stud Tensioner (800 Bar), Dial Gauges, Rigging Shackles",
                targetLocalPosition = new Vector3(0f, 0.5f, 0.0f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "3. Rotor Blade Clearance & Borescope Inspection",
                targetSubsystem = "High-Pressure Rotor Blades",
                instructionText = "Insert flexible articulable borescope through inspection port. Inspect Stage 1-4 blades for dynamic creep, leading-edge erosion, and verify radial shroud clearance (Nominal: 1.85mm - 2.30mm).",
                safetyNotice = "Do not rotate turbine shaft with turning gear while borescope probe is inserted.",
                requiredTools = "HD Industrial Video Borescope, Precision Feeler Gauge Set, Depth Micrometer",
                targetLocalPosition = new Vector3(0f, 0.2f, 0.3f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "4. Bearing #2 Housing Breaching & Oil Sample Extraction",
                targetSubsystem = "Thrust Bearing #2",
                instructionText = "Remove bearing cap. Extract 250ml lube oil sample for spectrographic particle analysis (ferrography). Inspect hydrodynamic tilting-pad babbitt surfaces for micro-spalling or fatigue cracks.",
                safetyNotice = "Avoid skin contact with degraded synthetic turbine lubricating oils.",
                requiredTools = "Clean Oil Sampling Bottle, Torque Wrench (140 Nm), Plastigauge Set",
                targetLocalPosition = new Vector3(0f, 0.3f, -0.6f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "5. Tilting Pad Replacement & Clearance Verification",
                targetSubsystem = "Thrust Bearing #2",
                instructionText = "Fit replacement PTFE/Babbitt bearing pads. Check oil clearance using Plastigauge (Nominal oil film thickness: 0.12mm - 0.18mm). Re-torque bearing cap to 320 Nm.",
                safetyNotice = "Verify correct pad orientation and oil orifice alignment pins are fully engaged.",
                requiredTools = "Replacement Tilting Pad Set, Precision Micrometer, Calibrated Torque Wrench",
                targetLocalPosition = new Vector3(0f, 0.25f, -0.6f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "6. Laser Shaft Alignment & Warm-Up Commissioning",
                targetSubsystem = "Turbine-Generator Coupling",
                instructionText = "Mount wireless laser alignment sensors across coupling. Verify angular misalignment < 0.03mm and parallel offset < 0.04mm. Engage turning gear at 15 RPM for 4 hours before slow steam roll.",
                safetyNotice = "Clear all personnel from coupling guard perimeter before activating turning gear.",
                requiredTools = "Dual Laser Alignment System, Shims (Stainless Steel), Vibration Analyzer",
                targetLocalPosition = new Vector3(0f, 0.1f, -1.4f)
            });
        }

        // ==================== GAS TURBINE SOP ====================
        private void InitializeGasTurbineProcedure()
        {
            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "1. Engine Shutdown & Fuel System Isolation",
                targetSubsystem = "Fuel System & Combustor",
                instructionText = "Execute controlled engine shutdown sequence. Close fuel shutoff valve (SOV). Purge fuel manifold with dry nitrogen. Confirm zero fuel pressure at nozzle rail and EGT decay below 150°C.",
                safetyNotice = "CRITICAL: Residual fuel vapor explosion hazard. Verify gas-free atmosphere with LEL detector before opening access panels.",
                requiredTools = "LEL Gas Detector, Nitrogen Purge Kit, Calibrated Fuel Pressure Gauge, IR Pyrometer",
                targetLocalPosition = new Vector3(0f, 0.35f, 0.5f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "2. Compressor Fan Blade FOD Inspection",
                targetSubsystem = "Fan Blade Assembly",
                instructionText = "Conduct full 360° visual inspection of all fan blades through the inlet cowl. Check for bird strike FOD nicks, leading-edge erosion, and chord-wise cracks using fluorescent dye penetrant.",
                safetyNotice = "Ensure engine cannot be motored. Install intake and exhaust blanking covers.",
                requiredTools = "Fluorescent Dye Penetrant Kit, UV Lamp, Calibrated Blade Inspection Mirror, Borescope",
                targetLocalPosition = new Vector3(0f, 0.2f, 1.4f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "3. Combustion Chamber Liner & Nozzle Inspection",
                targetSubsystem = "Annular Combustion Chamber",
                instructionText = "Remove 2 igniter plugs for borescope access. Inspect combustor liner for hot spots, TBC spalling, and hairline cracks. Inspect fuel nozzle tips for coking/carbon buildup and spray pattern blockage.",
                safetyNotice = "Combustor liner segments may contain residual ceramic TBC particles — wear respiratory protection.",
                requiredTools = "Articulated HD Borescope, Nozzle Flow Test Bench, Ultrasonic Thickness Gauge",
                targetLocalPosition = new Vector3(0f, 0.35f, 0.3f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "4. HPT Blade Creep & Cooling Hole Verification",
                targetSubsystem = "High-Pressure Turbine (HPT)",
                instructionText = "Borescope Stage 1 HPT nozzle guide vanes and blades. Measure blade tip clearance (nominal 1.0-1.5mm). Verify film cooling holes are unblocked using compressed air flow test. Check for thermal fatigue cracking at platform fillets.",
                safetyNotice = "Single-crystal blade fragments are extremely sharp. Handle with cut-resistant gloves.",
                requiredTools = "Borescope with Measurement Probe, Tip Clearance Gauge, Compressed Air Test Rig",
                targetLocalPosition = new Vector3(0f, 0.2f, 0.0f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "5. Exhaust Nozzle & Mixer Inspection",
                targetSubsystem = "Exhaust Nozzle & Mixer",
                instructionText = "Inspect exhaust mixer lobes for fatigue cracking and thermal buckling. Check convergent nozzle flap actuators for free movement and correct travel. Verify chevron attachment hardware torque.",
                safetyNotice = "Exhaust section may retain heat for 4+ hours. Verify surface temp < 60°C before contact.",
                requiredTools = "Torque Wrench Set, Feeler Gauges, Digital Caliper, IR Thermometer",
                targetLocalPosition = new Vector3(0f, 0.15f, -1.3f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "6. Engine Ground Run & Performance Verification",
                targetSubsystem = "Full Engine System",
                instructionText = "Conduct ground run to idle, then step to 85% N1. Record EGT spread across thermocouples (max 10°C spread). Verify vibration < 25 µm at N1 and N2 probes. Check for oil leaks and fuel flow calibration.",
                safetyNotice = "Establish 50m jet blast exclusion zone. All personnel wear double hearing protection.",
                requiredTools = "Engine Ground Test Console, Vibration Analyzer, EGT Harness Monitor, Flow Meter",
                targetLocalPosition = new Vector3(0f, 0.3f, 0.0f)
            });
        }

        // ==================== HYDRO TURBINE SOP ====================
        private void InitializeHydroTurbineProcedure()
        {
            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "1. Dewatering & Penstock Isolation",
                targetSubsystem = "Penstock Water Inlet",
                instructionText = "Close intake gate and tailrace stoplog. Dewater spiral case and draft tube using dewatering pumps. Verify zero flow and atmospheric pressure in scroll case. Install ventilation fans in turbine pit.",
                safetyNotice = "CRITICAL: Drowning hazard during dewatering. Confined space entry permit required. Monitor O₂ levels (>19.5%).",
                requiredTools = "Dewatering Pumps, Confined Space Entry Kit, Multi-Gas Detector, Ventilation Fans",
                targetLocalPosition = new Vector3(-1.1f, 0.1f, 0f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "2. Wicket Gate Linkage & Servo Inspection",
                targetSubsystem = "Wicket Gate Ring",
                instructionText = "Inspect all 16-24 wicket gate trunnion bearings for play (max 0.1mm). Check hydraulic servo cylinder seals for leaks. Verify shift ring linkage shear pins are intact. Test full open/close stroke time (< 8 seconds).",
                safetyNotice = "Hydraulic servo pressure 160 Bar — isolate and bleed pressure before disconnecting lines.",
                requiredTools = "Dial Indicator Set, Hydraulic Test Gauge, Shear Pin Kit, Feeler Gauges",
                targetLocalPosition = new Vector3(0.5f, 0.35f, 0.5f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "3. Francis Runner Cavitation Inspection",
                targetSubsystem = "Francis Runner",
                instructionText = "Conduct visual and tactile inspection of all runner blade surfaces. Use laser surface profilometry to measure cavitation pitting depth (max allowable 2mm). Check blade-crown fillet welds with MT/PT inspection.",
                safetyNotice = "Runner blades have sharp trailing edges. Full PPE including cut-resistant gloves required.",
                requiredTools = "Laser Profilometer, MT/PT Inspection Kit, Underwater Camera (if partial dewater), Surface Roughness Gauge",
                targetLocalPosition = new Vector3(0f, -0.2f, 0f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "4. Guide Bearing & Thrust Bearing Inspection",
                targetSubsystem = "Generator Dome Bearings",
                instructionText = "Remove generator dome access covers. Inspect upper guide bearing segments, thrust bearing pads, and oil bath condition. Extract 500ml oil sample for particle count and water content analysis.",
                safetyNotice = "Thrust bearing carries full rotor weight (500+ tonnes). Never remove thrust pads without rotor supported on jack.",
                requiredTools = "Oil Sampling Kit, Particle Counter, Pad Thickness Gauge, Plastigauge, Lifting Jacks",
                targetLocalPosition = new Vector3(0f, 1.0f, 0f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "5. Draft Tube & Scroll Case Weld Inspection",
                targetSubsystem = "Spiral Scroll Case",
                instructionText = "Inspect spiral case weld seams using phased array ultrasonic testing (PAUT). Check draft tube elbow for cavitation damage and concrete spalling. Verify expansion joints and drain valves function.",
                safetyNotice = "Confined space with limited egress. Station safety attendant at all entry points.",
                requiredTools = "Phased Array UT Scanner, Concrete Rebound Hammer, Crack Width Gauge, Video Camera",
                targetLocalPosition = new Vector3(0.9f, 0.1f, 0f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "6. Watering-Up & Synchronization Test",
                targetSubsystem = "Full Hydro Unit",
                instructionText = "Remove all stoplogs and slowly fill scroll case over 4 hours. Verify all drain and vent valves closed. Speed-no-load test at 375 RPM. Check vibration, bearing temps, and wicket gate sync before grid connection.",
                safetyNotice = "Water filling generates significant forces. Ensure nobody is in turbine pit during watering-up.",
                requiredTools = "Vibration Analyzer, RTD Temperature Monitor, Synchronoscope, Power Quality Analyzer",
                targetLocalPosition = new Vector3(0f, 0.5f, 0f)
            });
        }

        // ==================== WIND TURBINE SOP ====================
        private void InitializeWindTurbineProcedure()
        {
            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "1. Turbine Shutdown & Rotor Lock Engagement",
                targetSubsystem = "Rotor Hub & Pitch System",
                instructionText = "Activate pitch-to-feather (90°) on all 3 blades. Engage mechanical rotor lock pin at designated azimuth position. Apply yaw brake. Verify zero rotation for 5 minutes before nacelle entry.",
                safetyNotice = "CRITICAL: Work at height (80-120m). Full harness with twin lanyard + self-retracting lifeline. Max wind speed for nacelle access: 12 m/s.",
                requiredTools = "Fall Protection Harness & Lanyards, Rotor Lock Pin, Wind Speed Meter (Anemometer), Radio Comms",
                targetLocalPosition = new Vector3(0f, 1.55f, 0.5f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "2. Gearbox Oil Sample & Filter Replacement",
                targetSubsystem = "Planetary Gearbox",
                instructionText = "Extract 500ml gearbox oil sample from drain port for laboratory analysis (particle count, water content, viscosity). Replace inline oil filter element. Check magnetic chip detector for metal particles. Record gearbox oil temperature trend.",
                safetyNotice = "Hot oil burn hazard if gearbox was running. Allow 2 hours cooling time. Oil disposal per MSDS regulations.",
                requiredTools = "Oil Sampling Kit, Replacement Filter Element, Magnetic Plug Inspection Kit, Viscosity Gauge",
                targetLocalPosition = new Vector3(0f, 1.55f, -0.1f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "3. Blade Leading-Edge Inspection (Rope Access)",
                targetSubsystem = "Composite Aerofoil Blades",
                instructionText = "With rotor locked, position blade at 6 o'clock. Rope-access team descends blade from hub. Inspect leading-edge protection tape for peeling (repatch if >50mm lifted). Check for delamination using tap test. Photograph all findings per IEC 61400-24.",
                safetyNotice = "Rope access per IRATA Level 2 minimum. Lightning risk — abort if storm within 30 km.",
                requiredTools = "Rope Access Kit, Inspection Camera, Leading-Edge Tape Kit, Tap Hammer, UV Flashlight (for resin cracks)",
                targetLocalPosition = new Vector3(0f, 2.5f, 0.5f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "4. Pitch System Calibration & Battery Test",
                targetSubsystem = "Rotor Hub & Spinner",
                instructionText = "Enter hub via nacelle hatch. Calibrate each blade's pitch encoder to reference mark (±0.1° accuracy). Load test emergency pitch battery by running feathering cycle on battery power alone. Record battery voltage under load.",
                safetyNotice = "Hub rotation hazard — verify rotor lock before entry. Emergency evacuation from hub only via nacelle.",
                requiredTools = "Pitch Encoder Calibration Tool, Battery Load Tester, Multimeter, Inclinometer",
                targetLocalPosition = new Vector3(0f, 1.55f, 0.5f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "5. Yaw System & Tower Bolt Torque Check",
                targetSubsystem = "Nacelle Housing & Tower",
                instructionText = "Inspect yaw ring gear teeth for pitting. Check yaw brake pad thickness (min 4mm). Torque-check tower flange bolts at first section joint using calibrated hydraulic torque wrench (per manufacturer spec). Check cable twist counter reading.",
                safetyNotice = "Tower internal climb requires fall arrest system clipped at all times. No solo climbing.",
                requiredTools = "Hydraulic Torque Wrench, Yaw Gear Inspection Camera, Brake Caliper Gauge, Cable Twist Counter",
                targetLocalPosition = new Vector3(0f, 0.5f, 0f)
            });

            procedureSteps.Add(new MaintenanceStep
            {
                stepTitle = "6. Restart & Power Curve Verification",
                targetSubsystem = "Full Wind Turbine System",
                instructionText = "Disengage rotor lock. Release yaw brake. Command pitch-to-operate (1-2°). Allow natural wind start. Verify power output tracks IEC power curve within ±3% at 8, 10, 12, 14 m/s. Check CMS vibration baseline.",
                safetyNotice = "Maintain exclusion zone below rotor sweep during restart. Blade tip speed up to 90 m/s.",
                requiredTools = "SCADA Remote Access Console, Vibration CMS Monitor, Power Quality Analyzer, Anemometer Logger",
                targetLocalPosition = new Vector3(0f, 1.55f, 0f)
            });
        }

        // ==================== VISUAL GUIDE POINTER ====================
        private void CreateGuidePointer()
        {
            guidePointerObj = new GameObject("AR_GuidePointer");
            guidePointerObj.transform.SetParent(this.transform, false);

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "PointerRing";
            ring.transform.SetParent(guidePointerObj.transform, false);
            ring.transform.localScale = new Vector3(0.4f, 0.02f, 0.4f);
            Destroy(ring.GetComponent<Collider>());

            MeshRenderer mr = ring.GetComponent<MeshRenderer>();
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            if (s == null) s = Shader.Find("Mobile/Particles/Additive");
            if (s == null) s = Shader.Find("Particles/Standard Unlit");
            if (s == null) s = Shader.Find("Standard");

            if (s != null)
            {
                Material m = new Material(s);
                m.color = new Color(0.2f, 0.8f, 1.0f, 0.9f);
                mr.material = m;
            }

            GameObject lightObj = new GameObject("PointerLight");
            lightObj.transform.SetParent(guidePointerObj.transform, false);
            guidePointerLight = lightObj.AddComponent<Light>();
            guidePointerLight.type = LightType.Point;
            guidePointerLight.range = 1.5f;
            guidePointerLight.intensity = 2.0f;
            guidePointerLight.color = Color.cyan;
        }

        private void Update()
        {
            if (guidePointerObj == null) return;

            guidePointerObj.SetActive(isMaintenanceModeActive);

            if (isMaintenanceModeActive)
            {
                float bob = Mathf.Sin(Time.time * 3f) * 0.06f;
                guidePointerObj.transform.localRotation = Quaternion.Euler(0f, Time.time * 60f, 0f);
                if (currentStepIndex >= 0 && currentStepIndex < procedureSteps.Count)
                {
                    Vector3 basePos = procedureSteps[currentStepIndex].targetLocalPosition;
                    guidePointerObj.transform.localPosition = basePos + new Vector3(0f, bob, 0f);
                }
            }
        }

        public void NextStep()
        {
            if (currentStepIndex < procedureSteps.Count - 1)
            {
                currentStepIndex++;
                UpdateGuidePointerVisual();
            }
        }

        public void PreviousStep()
        {
            if (currentStepIndex > 0)
            {
                currentStepIndex--;
                UpdateGuidePointerVisual();
            }
        }

        public void SetStep(int index)
        {
            if (index >= 0 && index < procedureSteps.Count)
            {
                currentStepIndex = index;
                UpdateGuidePointerVisual();
            }
        }

        public MaintenanceStep GetCurrentStep()
        {
            if (procedureSteps.Count == 0) return null;
            return procedureSteps[Mathf.Clamp(currentStepIndex, 0, procedureSteps.Count - 1)];
        }

        private void UpdateGuidePointerVisual()
        {
            if (guidePointerObj == null || procedureSteps.Count == 0) return;
            guidePointerObj.transform.localPosition = procedureSteps[currentStepIndex].targetLocalPosition;
        }
    }
}

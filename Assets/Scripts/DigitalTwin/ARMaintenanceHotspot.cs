using UnityEngine;
using UnityEngine.UI;

namespace DigitalTwin
{
    /// <summary>
    /// Component subsystems for all 4 real-life turbine archetypes.
    /// Each turbine type has 5 key inspection points with educational knowledge.
    /// </summary>
    public enum ComponentSubsystem
    {
        // === STEAM TURBINE (5 subsystems) ===
        InletSteamValve,
        FrontJournalBearing1,
        HighPressureRotorBlades,
        ThrustBearing2,
        ExhaustDiffuser,

        // === GAS TURBINE (5 subsystems) ===
        GasFanBlades,
        GasCombustionChamber,
        GasHPTurbine,
        GasLPTurbine,
        GasExhaustNozzle,

        // === HYDRO TURBINE (5 subsystems) ===
        HydroScrollCase,
        HydroPenstock,
        HydroWicketGates,
        HydroFrancisRunner,
        HydroGeneratorDome,

        // === WIND TURBINE (5 subsystems) ===
        WindTowerBase,
        WindNacelle,
        WindRotorHub,
        WindBlades,
        WindGearbox
    }

    /// <summary>
    /// 3D AR Spatial Hotspot / Interactive Holographic Marker attached to physical turbine sub-assemblies.
    /// Provides real-time component health status, visual glowing alert beacon, educational knowledge,
    /// and inspection trigger on tap. Supports all 4 real-life turbine archetypes.
    /// </summary>
    public class ARMaintenanceHotspot : MonoBehaviour
    {
        public ComponentSubsystem subsystem = ComponentSubsystem.ThrustBearing2;
        public string componentName = "Thrust Bearing #2";
        [TextArea(2, 5)]
        public string componentDescription = "Hydrodynamic tilting-pad thrust bearing. Absorbs axial thrust from steam expansion.";

        [Header("=== Visual Beacon ===")]
        public Color normalColor = new Color(0.1f, 0.9f, 0.3f, 0.85f);
        public Color warningColor = new Color(1.0f, 0.85f, 0.1f, 0.95f);
        public Color criticalColor = new Color(1.0f, 0.15f, 0.15f, 0.95f);

        private GameObject beaconObj;
        private MeshRenderer beaconRenderer;
        private Light beaconLight;
        private Material beaconMaterial;
        private TurbineAIEngine aiEngine;
        private TurbineTelemetry telemetry;

        private void Start()
        {
            // Get AI and telemetry from the same turbine GameObject (parent hierarchy)
            aiEngine = GetComponentInParent<TurbineAIEngine>();
            telemetry = GetComponentInParent<TurbineTelemetry>();
            if (aiEngine == null) aiEngine = FindAnyObjectByType<TurbineAIEngine>();
            if (telemetry == null) telemetry = FindAnyObjectByType<TurbineTelemetry>();
            CreateBeaconVisual();
        }

        private void CreateBeaconVisual()
        {
            beaconObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            beaconObj.name = componentName + "_Beacon";
            beaconObj.transform.SetParent(this.transform, false);
            beaconObj.transform.localPosition = Vector3.zero;
            beaconObj.transform.localScale = Vector3.one * 0.18f;

            Destroy(beaconObj.GetComponent<Collider>());

            if (GetComponent<Collider>() == null)
            {
                SphereCollider sc = gameObject.AddComponent<SphereCollider>();
                sc.radius = 0.28f;
            }

            beaconRenderer = beaconObj.GetComponent<MeshRenderer>();

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Standard");

            if (shader != null)
            {
                beaconMaterial = new Material(shader);
                beaconMaterial.color = normalColor;
                beaconRenderer.material = beaconMaterial;
            }

            GameObject lightObj = new GameObject("BeaconLight");
            lightObj.transform.SetParent(beaconObj.transform, false);
            beaconLight = lightObj.AddComponent<Light>();
            beaconLight.type = LightType.Point;
            beaconLight.range = 0.8f;
            beaconLight.intensity = 1.2f;
            beaconLight.color = normalColor;
        }

        private void Update()
        {
            if (beaconObj == null) return;

            float pulse = 1.0f + Mathf.Sin(Time.time * 4.0f) * 0.15f;
            beaconObj.transform.localScale = Vector3.one * (0.18f * pulse);

            Color targetColor = normalColor;

            if (aiEngine != null)
            {
                string diag = aiEngine.diagnosedFailureMode ?? "";

                // === STEAM TURBINE SUBSYSTEMS ===
                switch (subsystem)
                {
                    case ComponentSubsystem.ThrustBearing2:
                        if (diag.Contains("Bearing") || diag.Contains("Spallation"))
                            targetColor = criticalColor;
                        else if (telemetry != null && telemetry.bearing2TempC > 80f)
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.HighPressureRotorBlades:
                        if (diag.Contains("Imbalance") || diag.Contains("Blade") || diag.Contains("Rotor") || diag.Contains("Creep"))
                            targetColor = criticalColor;
                        else if (telemetry != null && telemetry.vibrationRMS > 3.5f)
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.InletSteamValve:
                        if (diag.Contains("Seal") || diag.Contains("Valve") || diag.Contains("Leak") || diag.Contains("Bypass"))
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.FrontJournalBearing1:
                        if (telemetry != null && telemetry.bearing1TempC > 80f)
                            targetColor = warningColor;
                        if (diag.Contains("Bearing"))
                            targetColor = criticalColor;
                        break;

                    case ComponentSubsystem.ExhaustDiffuser:
                        if (diag.Contains("Seal") || diag.Contains("Leak"))
                            targetColor = warningColor;
                        break;

                    // === GAS TURBINE SUBSYSTEMS ===
                    case ComponentSubsystem.GasFanBlades:
                        if (diag.Contains("Surge") || diag.Contains("Compressor"))
                            targetColor = criticalColor;
                        else if (telemetry != null && telemetry.vibrationRMS > 3.5f)
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.GasCombustionChamber:
                        if (diag.Contains("Combustor") || diag.Contains("Overheat") || diag.Contains("TIT"))
                            targetColor = criticalColor;
                        else if (telemetry != null && telemetry.turbineEntryTempTIT > 1380f)
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.GasHPTurbine:
                        if (diag.Contains("HPT") || diag.Contains("Creep") || diag.Contains("Thermal"))
                            targetColor = criticalColor;
                        else if (telemetry != null && telemetry.turbineEntryTempTIT > 1350f)
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.GasLPTurbine:
                        if (diag.Contains("Blade") || diag.Contains("Fatigue"))
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.GasExhaustNozzle:
                        if (diag.Contains("Nozzle") || diag.Contains("Coking") || diag.Contains("Fuel"))
                            targetColor = warningColor;
                        break;

                    // === HYDRO TURBINE SUBSYSTEMS ===
                    case ComponentSubsystem.HydroScrollCase:
                        if (diag.Contains("Cavitation") || diag.Contains("Pitting"))
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.HydroPenstock:
                        if (telemetry != null && telemetry.hydraulicHeadMeters < 140f)
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.HydroWicketGates:
                        if (diag.Contains("Wicket") || diag.Contains("Jam") || diag.Contains("Gate"))
                            targetColor = criticalColor;
                        else if (diag.Contains("Servo") || diag.Contains("Actuator"))
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.HydroFrancisRunner:
                        if (diag.Contains("Cavitation") || diag.Contains("Runner") || diag.Contains("Pitting") || diag.Contains("Erosion"))
                            targetColor = criticalColor;
                        else if (telemetry != null && telemetry.cavitationSigma > 0.06f)
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.HydroGeneratorDome:
                        if (telemetry != null && telemetry.bearing1TempC > 80f)
                            targetColor = warningColor;
                        break;

                    // === WIND TURBINE SUBSYSTEMS ===
                    case ComponentSubsystem.WindTowerBase:
                        if (telemetry != null && telemetry.vibrationRMS > 4.0f)
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.WindNacelle:
                        if (diag.Contains("Yaw") || diag.Contains("Pitch"))
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.WindRotorHub:
                        if (diag.Contains("Pitch") || diag.Contains("Slip") || diag.Contains("Actuator"))
                            targetColor = criticalColor;
                        break;

                    case ComponentSubsystem.WindBlades:
                        if (diag.Contains("Delamination") || diag.Contains("Blade") || diag.Contains("Erosion"))
                            targetColor = criticalColor;
                        else if (diag.Contains("Imbalance"))
                            targetColor = warningColor;
                        break;

                    case ComponentSubsystem.WindGearbox:
                        if (diag.Contains("Gearbox") || diag.Contains("Pitting") || diag.Contains("Micropitting"))
                            targetColor = criticalColor;
                        else if (telemetry != null && telemetry.gearboxOilTempC > 70f)
                            targetColor = warningColor;
                        break;
                }
            }

            if (beaconMaterial != null)
            {
                Color c = Color.Lerp(beaconMaterial.color, targetColor, Time.deltaTime * 5f);
                beaconMaterial.color = c;
                if (beaconMaterial.HasProperty("_BaseColor"))
                    beaconMaterial.SetColor("_BaseColor", c);
                if (beaconMaterial.HasProperty("_Color"))
                    beaconMaterial.SetColor("_Color", c);
            }
            if (beaconLight != null)
            {
                beaconLight.color = targetColor;
                beaconLight.intensity = 1.2f * pulse;
            }
        }

        private void OnMouseDown()
        {
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            TurbineDigitalTwinUI ui = FindAnyObjectByType<TurbineDigitalTwinUI>();
            if (ui != null)
            {
                ui.ShowComponentInspectionPopup(GetInspectionDetails());
            }
        }

        /// <summary>
        /// Returns detailed inspection information with live telemetry and educational knowledge
        /// for each subsystem across all 4 turbine types.
        /// </summary>
        public string GetInspectionDetails()
        {
            string status = "STATUS: NOMINAL";
            string metrics = "";
            string knowledge = "";

            if (telemetry != null)
            {
                switch (subsystem)
                {
                    // ==================== STEAM TURBINE ====================
                    case ComponentSubsystem.ThrustBearing2:
                        status = (telemetry.bearing2TempC > 90f) ? "STATUS: CRITICAL OVERHEAT" :
                                 (telemetry.bearing2TempC > 80f) ? "STATUS: ADVISORY WARNING" : "STATUS: OPTIMAL";
                        metrics = $"Temp: {telemetry.bearing2TempC:F1}°C (Max 82°C) | Vib: {telemetry.vibrationRMS:F2} mm/s | Lube Oil: {telemetry.lubeOilPressureBar:F2} Bar";
                        knowledge = "• FUNCTION: Absorbs massive axial thrust generated by steam expanding through reaction blade stages.\n" +
                                    "• CONSTRUCTION: Hydrodynamic tilting-pad design; babbitt pads rock on spherical pivots to form self-adjusting oil wedge.\n" +
                                    "• MATERIALS: SAE 49 / ASTM B23 Grade 2 tin-based Babbitt alloy (89% Sn, 7.5% Sb, 3.5% Cu) on steel backing.\n" +
                                    "• FAILURE MODES: Pad wiping from oil film collapse, fatigue spallation, thermal discoloration, micro-pitting.\n" +
                                    "• MAINTENANCE: Plastigauge clearance check (0.12-0.18mm nominal), ferrographic oil debris monitoring.";
                        break;

                    case ComponentSubsystem.HighPressureRotorBlades:
                        status = (telemetry.vibrationRMS > 5.5f) ? "STATUS: SEVERE IMBALANCE" :
                                 (telemetry.vibrationRMS > 3.5f) ? "STATUS: ELEVATED VIBRATION" : "STATUS: OPTIMAL";
                        metrics = $"Eccentricity: {telemetry.shaftEccentricityMicrons:F1} µm | Speed: {telemetry.shaftSpeedRPM:F0} RPM | Steam Flow: {telemetry.steamMassFlowTh:F0} t/h";
                        knowledge = "• FUNCTION: Extracts enthalpy from 540°C supercritical steam, converting thermal energy into shaft torque.\n" +
                                    "• CONSTRUCTION: Multi-stage impulse and 50% reaction blading with fir-tree root fastenings and integral shrouds.\n" +
                                    "• MATERIALS: Inconel 718 / Nimonic 80A nickel superalloys and 12Cr martensitic stainless steel.\n" +
                                    "• FAILURE MODES: High-temperature dynamic creep deflection, leading-edge solid particle erosion, blade root fretting.\n" +
                                    "• MAINTENANCE: Articulated video borescope inspection; radial tip shroud clearance (1.85-2.30mm nominal).";
                        break;

                    case ComponentSubsystem.InletSteamValve:
                        status = (telemetry.faultPressureDropOffset > 10f) ? "STATUS: SEAL BYPASS DETECTED" : "STATUS: OPTIMAL";
                        metrics = $"Inlet P: {telemetry.steamInletPressureBar:F1} Bar | Inlet Temp: {telemetry.steamInletTempC:F1}°C | Flow: {telemetry.steamMassFlowTh:F0} t/h";
                        knowledge = "• FUNCTION: Throttles and distributes high-pressure live steam to nozzle chests via electro-hydraulic governor.\n" +
                                    "• CONSTRUCTION: Main Steam Stop Valve (MSV) combined with multi-valve Governor Control rack.\n" +
                                    "• MATERIALS: Forged 1% CrMoV alloy steel body with Stellite 6 cobalt-hardfaced seats and nitrided stems.\n" +
                                    "• FAILURE MODES: Steam cutting of valve seats, stem binding from oxide jacking, hydraulic actuator seal failure.\n" +
                                    "• SAFETY: Spring-assisted hydraulic quick-close trip mechanism shuts steam flow in < 0.25 seconds on trip.";
                        break;

                    case ComponentSubsystem.FrontJournalBearing1:
                        status = (telemetry.bearing1TempC > 85f) ? "STATUS: ELEVATED TEMP" : "STATUS: OPTIMAL";
                        metrics = $"Temp: {telemetry.bearing1TempC:F1}°C (Max 80°C) | Vib: {telemetry.vibrationRMS:F2} mm/s | ISO Zone: {(telemetry.vibrationRMS < 2.8f ? "A" : "B")}";
                        knowledge = "• FUNCTION: Supports high-pressure rotor radial load and maintains precise alignment with casing labyrinth seals.\n" +
                                    "• CONSTRUCTION: Split-sleeve hydrodynamic bearing with dual orthogonal proximity probe sensor mountings.\n" +
                                    "• SENSORS: X-Y eddy-current displacement sensors for real-time shaft dynamic orbit and shaft centerline monitoring.\n" +
                                    "• FAILURE MODES: Oil whirl/whip instability, babbitt fatigue, electrical shaft current pitting from grounding brush wear.\n" +
                                    "• ALARMS: 82°C alarm warning, 90°C emergency trip lockout threshold.";
                        break;

                    case ComponentSubsystem.ExhaustDiffuser:
                        status = "STATUS: OPTIMAL";
                        metrics = $"Condenser Vacuum: {telemetry.condenserVacuumMbar:F1} mbar | Power Output: {telemetry.powerOutputMW:F1} MW";
                        knowledge = "• FUNCTION: Expands low-pressure exhaust steam, converting residual velocity into pressure recovery before condensation.\n" +
                                    "• CONSTRUCTION: Aerodynamic diffuser duct with internal turning vanes leading to surface condenser tube bundles.\n" +
                                    "• OPERATING CONDITIONS: Maintains 48 mbar absolute vacuum; condensing water circulates at 25,000 m³/h.\n" +
                                    "• FAILURE MODES: Atmospheric air ingress through rupture diaphragms, condenser cooling tube pinhole leaks, erosion.\n" +
                                    "• IMPORTANCE: Every 10 mbar vacuum loss reduces power plant thermodynamic cycle efficiency by ~1.2%.";
                        break;

                    // ==================== GAS TURBINE ====================
                    case ComponentSubsystem.GasFanBlades:
                        status = (telemetry.vibrationRMS > 5.0f) ? "STATUS: HIGH VIBRATION" :
                                 (telemetry.vibrationRMS > 3.5f) ? "STATUS: ELEVATED VIBRATION" : "STATUS: OPTIMAL";
                        metrics = $"Fan Speed (N1): {telemetry.n1FanRPM:F0} RPM | Vib: {telemetry.vibrationRMS:F2} mm/s | CPR: {telemetry.compressorPressureRatio:F1}:1";
                        knowledge = "• FUNCTION: Induces mass airflow into core and bypass ducts, generating up to 80% of total turbofan thrust.\n" +
                                    "• CONSTRUCTION: 24 wide-chord, hollow titanium blades without mid-span dampers, diffusion bonded and superplastically formed.\n" +
                                    "• MATERIALS: Ti-6Al-4V Grade 5 titanium alloy with polyurethane leading-edge protective erosion tape.\n" +
                                    "• FAILURE MODES: Foreign Object Damage (FOD/bird strikes), acoustic flutter, root fretting fatigue in disc dovetails.\n" +
                                    "• INSPECTION: Fluorescent dye penetrant inspection (FPI) and eddy current testing for micro-fissure detection.";
                        break;

                    case ComponentSubsystem.GasCombustionChamber:
                        status = (telemetry.turbineEntryTempTIT > 1400f) ? "STATUS: TIT EXCEEDANCE" :
                                 (telemetry.turbineEntryTempTIT > 1380f) ? "STATUS: NEAR THERMAL LIMIT" : "STATUS: OPTIMAL";
                        metrics = $"TIT: {telemetry.turbineEntryTempTIT:F0}°C (Max 1400°C) | Fuel Flow: {telemetry.jetFuelFlowKgH:F0} kg/h | Core (N2): {telemetry.n2CoreRPM:F0} RPM";
                        knowledge = "• FUNCTION: Mixes compressed air with atomized Jet-A fuel in stoichiometric ratio, sustaining continuous 2000°C flame.\n" +
                                    "• CONSTRUCTION: Annular liner with effusive cooling holes, 24 dry low-NOx (DLN) dual-orifice fuel nozzles, spark igniters.\n" +
                                    "• MATERIALS: Hastelloy X / Haynes 230 nickel-chromium superalloys with 200µm Yttria-Stabilized Zirconia (YSZ) TBC.\n" +
                                    "• FAILURE MODES: Thermal Barrier Coating (TBC) spallation, fuel nozzle carbon coking, liner thermal buckling, flashback.\n" +
                                    "• MONITORING: Multi-thermocouple exhaust gas temperature (EGT) rake detecting circumferential temperature spread.";
                        break;

                    case ComponentSubsystem.GasHPTurbine:
                        status = (telemetry.turbineEntryTempTIT > 1395f) ? "STATUS: THERMAL CREEP RISK" :
                                 (telemetry.vibrationRMS > 3.5f) ? "STATUS: ELEVATED VIBRATION" : "STATUS: OPTIMAL";
                        metrics = $"TIT: {telemetry.turbineEntryTempTIT:F0}°C | N2 Core: {telemetry.n2CoreRPM:F0} RPM | Thrust: {telemetry.netThrustKN:F1} kN";
                        knowledge = "• FUNCTION: Extracts energy from 1380°C gas stream to drive the high-pressure compressor (HPC) spool at 14,200 RPM.\n" +
                                    "• CONSTRUCTION: Single-crystal (SX) casting eliminating grain boundaries; 500+ laser-drilled film-cooling air holes per blade.\n" +
                                    "• MATERIALS: CMSX-4 second-generation single-crystal nickel superalloy with platinum-aluminide bond coat.\n" +
                                    "• FAILURE MODES: High-temperature stress rupture (creep), hot corrosion/oxidation, blade tip shroud rub wear.\n" +
                                    "• COOLING: Bleed air from HPC Stage 9 flows through internal multi-pass serpentine cooling passages.";
                        break;

                    case ComponentSubsystem.GasLPTurbine:
                        status = (telemetry.vibrationRMS > 4.0f) ? "STATUS: VIBRATION WARNING" : "STATUS: OPTIMAL";
                        metrics = $"Power: {telemetry.powerOutputMW:F1} MW | Shaft Speed: {telemetry.shaftSpeedRPM:F0} RPM | Vib: {telemetry.vibrationRMS:F2} mm/s";
                        knowledge = "• FUNCTION: Expands partially cooled gas over 4-6 stages to drive the front low-pressure fan via concentric inner shaft.\n" +
                                    "• CONSTRUCTION: Directionally Solidified (DS) turbine blades with fir-tree root attachments and interlocking tip shrouds.\n" +
                                    "• MATERIALS: IN-738LC and Mar-M-247 directionally solidified nickel-base alloys.\n" +
                                    "• FAILURE MODES: High-cycle fatigue (HCF) from wake passing excitation, interstage labyrinth seal honeycomb degradation.\n" +
                                    "• ADVANTAGE: Aerodynamic efficiency exceeds 92%, extracting maximum kinetic energy before exhaust discharge.";
                        break;

                    case ComponentSubsystem.GasExhaustNozzle:
                        status = "STATUS: OPTIMAL";
                        metrics = $"Net Thrust: {telemetry.netThrustKN:F1} kN | Core Speed: {telemetry.n2CoreRPM:F0} RPM";
                        knowledge = "• FUNCTION: Accelerates exhaust gases to sonic/supersonic velocity, maximizing momentum flux and net propulsive thrust.\n" +
                                    "• CONSTRUCTION: Convergent nozzle duct featuring mixer lobes that blend high-temperature core gas with cold bypass flow.\n" +
                                    "• MATERIALS: Inconel 625 and titanium honeycomb acoustic panels lined with perforated ceramic noise blankets.\n" +
                                    "• ACOUSTICS: Chevron serrated trailing edges break up large turbulent shear eddies, reducing jet takeoff noise by 3-4 dB.\n" +
                                    "• FAILURE MODES: Thermal fatigue cracking on mixer lobes, acoustic panel disbonding, nozzle flap actuator wear.";
                        break;

                    // ==================== HYDRO TURBINE ====================
                    case ComponentSubsystem.HydroScrollCase:
                        status = "STATUS: OPTIMAL";
                        metrics = $"Flow: {telemetry.waterFlowRateM3s:F1} m³/s | Head: {telemetry.hydraulicHeadMeters:F1} m | Power: {telemetry.powerOutputMW:F1} MW";
                        knowledge = "• FUNCTION: Decelerates and distributes water evenly around the runner circumference with uniform static pressure.\n" +
                                    "• CONSTRUCTION: Spiral volute made of rolled structural steel plates with decreasing diameter, embedded in powerhouse mass concrete.\n" +
                                    "• MATERIALS: ASTM A516 Grade 70 carbon steel plates with full-penetration submerged arc welds and internal epoxy coating.\n" +
                                    "• HYDRODYNAMICS: Logarithmic spiral geometry ensures constant tangential velocity according to free-vortex theory.\n" +
                                    "• FAILURE MODES: Weld joint fatigue from pressure pulsation, sediment scouring/silt erosion on bottom invert plates.";
                        break;

                    case ComponentSubsystem.HydroPenstock:
                        status = (telemetry.hydraulicHeadMeters < 140f) ? "STATUS: REDUCED HEAD" : "STATUS: OPTIMAL";
                        metrics = $"Head: {telemetry.hydraulicHeadMeters:F1} m | Flow: {telemetry.waterFlowRateM3s:F1} m³/s | Gate: {telemetry.wicketGateOpeningPct:F0}%";
                        knowledge = "• FUNCTION: High-pressure conduit delivering water under gravitational head from dam reservoir to turbine scroll case.\n" +
                                    "• CONSTRUCTION: Steel-lined tunnel or surface pipe (3.5m diameter, 25mm wall thickness) with expansion joints and thrust blocks.\n" +
                                    "• WATER HAMMER: Designed to withstand Joukowsky transient pressure spikes (up to 220 Bar) during sudden full-load trips.\n" +
                                    "• SAFETY: Guarded by upstream spherical or biplane butterfly valve with counterweight gravitational emergency drop shutoff.\n" +
                                    "• MAINTENANCE: Ultrasonic wall thickness gauging, ultrasonic phased array weld testing, inner anti-corrosion recoating.";
                        break;

                    case ComponentSubsystem.HydroWicketGates:
                        status = (telemetry.faultPressureDropOffset > 5f) ? "STATUS: SERVO JAM DETECTED" : "STATUS: OPTIMAL";
                        metrics = $"Gate Opening: {telemetry.wicketGateOpeningPct:F0}% | Flow: {telemetry.waterFlowRateM3s:F1} m³/s | Cavitation σ: {telemetry.cavitationSigma:F3}";
                        knowledge = "• FUNCTION: Regulates turbine discharge flow rate and directs water at optimal entry angle into Francis runner blades.\n" +
                                    "• CONSTRUCTION: 20-24 synchronized aerodynamic guide vanes rotated by a massive hydraulic shift ring and linkages.\n" +
                                    "• MATERIALS: Cast CA6NM martensitic stainless steel with Greaseless PTFE-lined bronze trunnion bushings.\n" +
                                    "• SAFETY: Individual mechanical shear pins on each gate arm prevent catastrophic cascade damage if a boulder lodges in a gate.\n" +
                                    "• ACTUATION: Dual high-pressure hydraulic servo cylinders operating at 160 Bar with proportional electro-hydraulic servovalves.";
                        break;

                    case ComponentSubsystem.HydroFrancisRunner:
                        status = (telemetry.cavitationSigma > 0.065f) ? "STATUS: CAVITATION ACTIVE" :
                                 (telemetry.cavitationSigma > 0.055f) ? "STATUS: CAVITATION RISK" : "STATUS: OPTIMAL";
                        metrics = $"Runner Speed: {telemetry.hydroRunnerRPM:F0} RPM | Thoma σ: {telemetry.cavitationSigma:F3} | Net Power: {telemetry.powerOutputMW:F1} MW";
                        knowledge = "• FUNCTION: Heart of the hydroelectric turbine; extracts kinetic and pressure energy via reaction principle at 94% efficiency.\n" +
                                    "• CONSTRUCTION: Monobloc cast crown, 15 3D-curved hydrofoil blades, and band ring forming radial-to-axial water channel.\n" +
                                    "• MATERIALS: 13% Cr - 4% Ni martensitic stainless steel (CA6NM / EN 1.4313) offering superior cavitation resistance.\n" +
                                    "• CAVITATION: Occurs when local pressure drops below water vapor pressure, creating vapor bubbles that implode at 10,000 Bar.\n" +
                                    "• REPAIR: Automated robotic plasma-arc weld overlay cladding with cobalt-based Stellite or high-nickel stainless wire.";
                        break;

                    case ComponentSubsystem.HydroGeneratorDome:
                        status = (telemetry.bearing1TempC > 80f) ? "STATUS: BEARING WARM" : "STATUS: OPTIMAL";
                        metrics = $"Generator: {telemetry.shaftSpeedRPM:F0} RPM | Bearing Temp: {telemetry.bearing1TempC:F1}°C | Output: {telemetry.powerOutputMW:F1} MW";
                        knowledge = "• FUNCTION: Converts mechanical shaft power into 3-phase AC grid electricity synchronized at 50 Hz (16 salient poles @ 375 RPM).\n" +
                                    "• CONSTRUCTION: Umbrella-type rotor with high-pressure oil-lubricated tilting-pad thrust bearing supporting 800-tonne rotating load.\n" +
                                    "• STATOR: Class F epoxy-mica VPI (Vacuum Pressure Impregnation) insulation with water-jacket or forced-air cooling circuits.\n" +
                                    "• EXCITATION: Static brushless thyristor excitation system with Automatic Voltage Regulator (AVR) for reactive power support.\n" +
                                    "• PROTECTION: Differential protection (87G), reverse power, stator ground fault, loss of field, overfluxing (V/Hz).";
                        break;

                    // ==================== WIND TURBINE ====================
                    case ComponentSubsystem.WindTowerBase:
                        status = (telemetry.vibrationRMS > 4.0f) ? "STATUS: HIGH TOWER VIBRATION" : "STATUS: OPTIMAL";
                        metrics = $"Wind Speed: {telemetry.ambientWindSpeedMs:F1} m/s | Vib: {telemetry.vibrationRMS:F2} mm/s | Power: {telemetry.powerOutputMW:F2} MW";
                        knowledge = "• FUNCTION: Elevates the rotor hub to 100m height to capture high-velocity, low-turbulence laminar boundary layer wind.\n" +
                                    "• CONSTRUCTION: Conical tubular steel tower manufactured in 4 transportable sections, joined by heavy internal L-flanges.\n" +
                                    "• MATERIALS: S355NL high-strength structural steel; offshore variants use thick monopiles or 4-legged space-frame jackets.\n" +
                                    "• FOUNDATION: 800m³ reinforced concrete gravity foundation anchor with 160 pre-stressed high-tensile rock anchor bolts.\n" +
                                    "• DYNAMICS: Natural 1st bending frequency tuned between 1P (rotor rotational) and 3P (blade passing) excitation frequencies.";
                        break;

                    case ComponentSubsystem.WindNacelle:
                        status = (telemetry.nacelleYawErrorDeg > 8f) ? "STATUS: YAW ERROR WARNING" : "STATUS: OPTIMAL";
                        metrics = $"Yaw Error: {telemetry.nacelleYawErrorDeg:F1}° | Gearbox Oil: {telemetry.gearboxOilTempC:F1}°C | Generator: {telemetry.highSpeedGenRPM:F0} RPM";
                        knowledge = "• FUNCTION: Encloses drivetrain machinery, weather sensors, power electronics, and rotates 360° to face the wind vector.\n" +
                                    "• YAW SYSTEM: 6 electric yaw motor gearboxes with pinion drives engaging an external slewing ring gear and hydraulic friction brakes.\n" +
                                    "• CABLE UNTWIST: Automated controller algorithm reverses nacelle 720° when internal power drop cables reach twist limit.\n" +
                                    "• COOLING: Top-mounted radiator liquid-cooling circuits for generator and gearbox; dehumidified internal climate control.\n" +
                                    "• WEATHER MAST: Dual ultrasonic 3D anemometers and wind vanes providing feed-forward yaw and pitch control signals.";
                        break;

                    case ComponentSubsystem.WindRotorHub:
                        status = "STATUS: OPTIMAL";
                        metrics = $"Rotor Speed: {telemetry.lowSpeedRotorRPM:F1} RPM | Pitch: {telemetry.bladePitchAngleDeg:F1}° | Tip Speed Ratio: {telemetry.tipSpeedRatio:F2}";
                        knowledge = "• FUNCTION: Structural node connecting 3 aerofoil blades to the low-speed drivetrain shaft; houses pitch mechanisms.\n" +
                                    "• CONSTRUCTION: High-integrity nodular ductile iron casting (EN-GJS-400-18U-LT) rated for -40°C arctic impact toughness.\n" +
                                    "• PITCH SYSTEM: Independent AC servo-motor planetary pitch drives on each blade providing 0° (power) to 90° (feather) feathering.\n" +
                                    "• EMERGENCY FEATHER: Dedicated ultracapacitor / gel battery backup energy storage modules inside hub for failsafe aerodynamic braking.\n" +
                                    "• SLIP RING: Optical fiber and high-power slip ring transmits sensor telemetry and pitch motor power across rotating interface.";
                        break;

                    case ComponentSubsystem.WindBlades:
                        status = (telemetry.vibrationRMS > 3.8f) ? "STATUS: IMBALANCE" : "STATUS: OPTIMAL";
                        metrics = $"Pitch: {telemetry.bladePitchAngleDeg:F1}° | Rotor Speed: {telemetry.lowSpeedRotorRPM:F1} RPM | TSR: {telemetry.tipSpeedRatio:F2}";
                        knowledge = "• FUNCTION: Generates aerodynamic lift from incoming airflow, delivering mechanical rotational torque to rotor hub.\n" +
                                    "• DIMENSIONS: 68-meter length (140m rotor sweep diameter), capturing over 15,000 m² of wind swept area.\n" +
                                    "• MATERIALS: Glass-fiber and carbon-fiber spar caps embedded in vacuum-infused epoxy resin; balsa wood/PET foam shear webs.\n" +
                                    "• LIGHTNING PROTECTION: Copper tip receptors, internal heavy copper conductor downlead terminating at blade root spark gaps.\n" +
                                    "• FAILURE MODES: Leading-edge rain/hail erosion, trailing-edge adhesive bond separation, lightning punctures, delamination.";
                        break;

                    case ComponentSubsystem.WindGearbox:
                        status = (telemetry.gearboxOilTempC > 74f) ? "STATUS: OIL OVERTEMP" :
                                 (telemetry.gearboxOilTempC > 68f) ? "STATUS: ELEVATED TEMP" : "STATUS: OPTIMAL";
                        metrics = $"Oil Temp: {telemetry.gearboxOilTempC:F1}°C (Max 70°C) | Input: {telemetry.lowSpeedRotorRPM:F1} RPM → Output: {telemetry.highSpeedGenRPM:F0} RPM (1:110)";
                        knowledge = "• FUNCTION: Converts high-torque low-speed rotor rotation (12 RPM) to low-torque high-speed generator input (~1320 RPM).\n" +
                                    "• ARCHITECTURE: 1 planetary stage with 5 helical planet gears + 2 parallel helical gear stages (combined ratio 1:110).\n" +
                                    "• BEARINGS: Cylindrical roller bearings on planet carrier; spherical roller main bearing; four-point angular contact thrust.\n" +
                                    "• LUBRICATION: 400 liters ISO VG 320 full-synthetic polyalphaolefin (PAO) gear oil with 10µm dual off-line filter and cooler.\n" +
                                    "• CONDITION MONITORING: Inductive metal particle debris counter, oil moisture sensor, 8 high-frequency accelerometers for FFT mesh analysis.";
                        break;
                }
            }

            return $"<b><size=15>{componentName}</size></b>\n<color=#00E5FF>{status}</color>\n\n<b>LIVE TELEMETRY:</b>\n{metrics}\n\n<b>ENGINEERING KNOWLEDGE & SUBSYSTEM ANALYSIS:</b>\n{knowledge}\n\n<i>{componentDescription}</i>";
        }
    }
}

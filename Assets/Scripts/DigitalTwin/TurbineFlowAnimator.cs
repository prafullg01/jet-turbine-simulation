using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Visualizes internal fluid/gas flow paths inside each turbine archetype using
    /// directional particle systems that animate the working fluid through the machine:
    /// - Steam Turbine: Superheated steam flows from inlet valve → through HP/LP rotor stages → exhaust diffuser
    /// - Gas Turbine: Blue intake air → compressed core → orange combustion → exhaust thrust
    /// - Hydro Turbine: Cyan water flows from penstock → spiral scroll case → through wicket gates → Francis runner → draft tube
    /// - Wind Turbine: Translucent wind streamlines approaching and deflecting around rotor blades
    /// All flow particle speeds and emission rates dynamically scale with turbine load factor.
    /// </summary>
    public class TurbineFlowAnimator : MonoBehaviour
    {
        public bool isFlowVisible = true;

        // Steam flow systems
        private ParticleSystem steamInletFlow;
        private ParticleSystem steamRotorFlow;
        private ParticleSystem steamExhaustFlow;

        // Gas turbine flow systems
        private ParticleSystem gasIntakeFlow;
        private ParticleSystem gasCoreFlow;
        private ParticleSystem gasCombustionFlow;

        // Hydro turbine flow systems
        private ParticleSystem hydroPenstockFlow;
        private ParticleSystem hydroScrollFlow;
        private ParticleSystem hydroRunnerFlow;
        private ParticleSystem hydroDraftTubeFlow;

        // Wind turbine flow systems
        private ParticleSystem windApproachFlow;
        private ParticleSystem windWakeFlow;

        private TurbineFleetManager fleetManager;
        private Material particleMat;

        private void Start()
        {
            fleetManager = FindAnyObjectByType<TurbineFleetManager>();
            CreateParticleMaterial();
            BuildSteamFlowSystems();
            BuildGasFlowSystems();
            BuildHydroFlowSystems();
            BuildWindFlowSystems();
        }

        private void CreateParticleMaterial()
        {
            Shader shader = Shader.Find("Mobile/Particles/Additive");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Transparent");
            if (shader == null) shader = Shader.Find("Standard");

            particleMat = new Material(shader);

            // Create soft circle gradient texture
            Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(8, 8);
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center) / 8f;
                    float alpha = Mathf.Clamp01(1f - dist);
                    alpha = alpha * alpha;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            particleMat.mainTexture = tex;
        }

        // ==================== STEAM TURBINE FLOW ====================
        private void BuildSteamFlowSystems()
        {
            // Steam inlet: orange-white superheated steam entering from steam chest
            steamInletFlow = CreateFlowSystem("Flow_Steam_Inlet",
                new Vector3(-1.5f, 0.78f, 4.6f),          // Near steam chest
                new Vector3(0, -0.5f, -1f).normalized,     // Downward into rotor
                new Color(1f, 0.85f, 0.5f, 0.65f),         // Orange-white superheated
                0.08f, 0.25f, 1.2f, 2.5f, 8f, 60);

            // Steam flowing through rotor stages: becomes lighter as it expands
            steamRotorFlow = CreateFlowSystem("Flow_Steam_Rotor",
                new Vector3(-1.5f, 0.0f, 4.0f),            // Center of rotor
                new Vector3(0, 0, -1f),                     // Axial flow toward exhaust
                new Color(0.9f, 0.9f, 0.95f, 0.5f),        // White expanding steam
                0.1f, 0.4f, 1.5f, 2.0f, 15f, 80);

            // Steam exhaust: gray exhausted low-pressure steam to condenser
            steamExhaustFlow = CreateFlowSystem("Flow_Steam_Exhaust",
                new Vector3(-1.5f, -0.1f, 3.15f),          // Exhaust diffuser
                new Vector3(0, -0.4f, -1f).normalized,     // Downward to condenser
                new Color(0.75f, 0.78f, 0.82f, 0.45f),     // Gray spent steam
                0.15f, 0.55f, 2.0f, 1.8f, 12f, 60);
        }

        // ==================== GAS TURBINE FLOW ====================
        private void BuildGasFlowSystems()
        {
            // Blue cool intake air entering fan
            gasIntakeFlow = CreateFlowSystem("Flow_Gas_Intake",
                new Vector3(-4.5f, 0.0f, 5.4f),            // In front of fan
                new Vector3(0, 0, -1f),                     // Into engine
                new Color(0.4f, 0.7f, 1.0f, 0.5f),         // Cool blue air
                0.06f, 0.18f, 0.8f, 4.0f, 10f, 80);

            // Hot compressed core flow through combustor — orange/red
            gasCoreFlow = CreateFlowSystem("Flow_Gas_Core",
                new Vector3(-4.5f, 0.0f, 4.5f),            // Combustion zone
                new Vector3(0, 0, -1f),                     // Through core
                new Color(1f, 0.5f, 0.1f, 0.65f),          // Orange combustion
                0.05f, 0.15f, 0.6f, 5.5f, 6f, 100);

            // Exhaust thrust cone — hot red-orange
            gasCombustionFlow = CreateFlowSystem("Flow_Gas_Exhaust",
                new Vector3(-4.5f, 0.0f, 2.6f),            // Exhaust nozzle
                new Vector3(0, 0, -1f),                     // Thrust direction
                new Color(1f, 0.35f, 0.05f, 0.6f),         // Red-orange exhaust
                0.1f, 0.45f, 1.0f, 7.0f, 14f, 120);
        }

        // ==================== HYDRO TURBINE FLOW ====================
        private void BuildHydroFlowSystems()
        {
            // Penstock water inlet — high-pressure blue
            hydroPenstockFlow = CreateFlowSystem("Flow_Hydro_Penstock",
                new Vector3(-0.2f, -0.2f, 4.0f),           // Penstock inlet
                new Vector3(1f, 0, 0),                      // Into scroll case
                new Color(0.15f, 0.55f, 0.95f, 0.6f),      // Deep blue pressurized water
                0.08f, 0.3f, 1.4f, 3.5f, 10f, 80);

            // Spiral scroll case circular flow
            hydroScrollFlow = CreateFlowSystem("Flow_Hydro_Scroll",
                new Vector3(1.5f, 0.1f, 4.7f),             // Top of scroll case
                new Vector3(-0.5f, -0.2f, -1f).normalized, // Spiral inward
                new Color(0.2f, 0.6f, 0.9f, 0.55f),        // Cyan swirling water
                0.1f, 0.35f, 1.6f, 2.8f, 12f, 90);

            // Through Francis runner — fast downward
            hydroRunnerFlow = CreateFlowSystem("Flow_Hydro_Runner",
                new Vector3(1.5f, 0.0f, 4.0f),             // Runner center
                new Vector3(0, -1f, 0),                     // Downward axial discharge
                new Color(0.3f, 0.75f, 1f, 0.5f),          // Light blue
                0.08f, 0.28f, 0.9f, 3.2f, 8f, 70);

            // Draft tube discharge — dissipating flow
            hydroDraftTubeFlow = CreateFlowSystem("Flow_Hydro_DraftTube",
                new Vector3(1.5f, -0.9f, 3.6f),            // Draft tube outlet
                new Vector3(0, -0.6f, -0.8f).normalized,   // Downward-away
                new Color(0.4f, 0.78f, 0.95f, 0.4f),       // Light cyan dissipating
                0.15f, 0.55f, 2.0f, 1.5f, 14f, 50);
        }

        // ==================== WIND TURBINE FLOW ====================
        private void BuildWindFlowSystems()
        {
            // Approaching wind streamlines
            windApproachFlow = CreateFlowSystem("Flow_Wind_Approach",
                new Vector3(4.5f, 1.55f, 5.5f),            // In front of rotor
                new Vector3(0, 0, -1f),                     // Toward blades
                new Color(0.85f, 0.92f, 1.0f, 0.35f),      // Translucent wind
                0.03f, 0.1f, 1.5f, 3.0f, 20f, 100);

            // Turbulent wake behind rotor
            windWakeFlow = CreateFlowSystem("Flow_Wind_Wake",
                new Vector3(4.5f, 1.55f, 3.8f),            // Behind rotor
                new Vector3(0, 0, -1f),                     // Downwind wake
                new Color(0.7f, 0.82f, 0.95f, 0.25f),      // Faint wake turbulence
                0.08f, 0.35f, 2.5f, 1.5f, 18f, 70);
        }

        /// <summary>
        /// Creates a directional flow particle system positioned in world space.
        /// </summary>
        private ParticleSystem CreateFlowSystem(string name, Vector3 worldPos, Vector3 direction,
            Color color, float minSize, float maxSize, float lifetime, float speed,
            float coneAngle, int maxParticles)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(this.transform, false);
            obj.transform.position = worldPos;

            // Orient the emitter to face the direction of flow
            if (direction != Vector3.zero)
            {
                obj.transform.rotation = Quaternion.LookRotation(direction);
            }

            ParticleSystem ps = obj.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
            main.startColor = color;
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0f;

            var emission = ps.emission;
            emission.rateOverTime = 0f; // Start off, controlled by Update

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = coneAngle;
            shape.radius = 0.08f;

            // Size over lifetime: grow then fade
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            AnimationCurve sizeCurve = new AnimationCurve(
                new Keyframe(0f, 0.5f),
                new Keyframe(0.3f, 1.0f),
                new Keyframe(1f, 0.3f)
            );
            sol.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

            // Color over lifetime: fade alpha
            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0.2f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = gradient;

            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            if (renderer != null && particleMat != null)
            {
                renderer.material = particleMat;
            }

            return ps;
        }

        private void Update()
        {
            if (fleetManager == null) return;

            int sel = fleetManager.selectedIndex;
            TurbineTelemetry tel = fleetManager.GetActiveTelemetry();
            float load = (tel != null) ? tel.loadFactor : 0.75f;

            // Scale emission rate and speed based on load factor
            float steamRate = isFlowVisible && (sel == -1 || sel == 1) ? (20f + load * 60f) : 0f;
            float gasRate = isFlowVisible && (sel == -1 || sel == 0) ? (25f + load * 80f) : 0f;
            float hydroRate = isFlowVisible && (sel == -1 || sel == 2) ? (20f + load * 70f) : 0f;
            float windRate = isFlowVisible && (sel == -1 || sel == 3) ? (15f + load * 50f) : 0f;

            float speedMul = 0.4f + load * 0.8f;

            // Steam flow
            SetFlowRate(steamInletFlow, steamRate, speedMul * 2.5f);
            SetFlowRate(steamRotorFlow, steamRate * 1.2f, speedMul * 2.0f);
            SetFlowRate(steamExhaustFlow, steamRate * 0.8f, speedMul * 1.8f);

            // Gas flow
            SetFlowRate(gasIntakeFlow, gasRate, speedMul * 4.0f);
            SetFlowRate(gasCoreFlow, gasRate * 1.3f, speedMul * 5.5f);
            SetFlowRate(gasCombustionFlow, gasRate * 1.5f, speedMul * 7.0f);

            // Hydro flow
            SetFlowRate(hydroPenstockFlow, hydroRate, speedMul * 3.5f);
            SetFlowRate(hydroScrollFlow, hydroRate * 1.1f, speedMul * 2.8f);
            SetFlowRate(hydroRunnerFlow, hydroRate * 1.3f, speedMul * 3.2f);
            SetFlowRate(hydroDraftTubeFlow, hydroRate * 0.7f, speedMul * 1.5f);

            // Wind flow
            SetFlowRate(windApproachFlow, windRate, speedMul * 3.0f);
            SetFlowRate(windWakeFlow, windRate * 0.6f, speedMul * 1.5f);
        }

        private void SetFlowRate(ParticleSystem ps, float rate, float speed)
        {
            if (ps == null) return;
            var em = ps.emission;
            em.rateOverTime = rate;
            var main = ps.main;
            main.startSpeed = speed;
        }

        public void ToggleFlow()
        {
            isFlowVisible = !isFlowVisible;
        }
    }
}

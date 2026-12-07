using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Manages dynamic physical particle effects, fault visual alerts, and environmental VFX
    /// across all 4 turbine archetypes:
    /// - High-pressure steam plumes on seal leaks and relief vents
    /// - Friction smoke and glowing thermal embers on bearing overheating
    /// - Cavitation froth and churning water spray on hydro turbines
    /// - Fuel coking smoke and exhaust heat glow on gas turbines
    /// - Gearbox friction smoke on wind turbine nacelles
    /// </summary>
    public class TurbineVFXManager : MonoBehaviour
    {
        private ParticleSystem steamPlumeVFX;
        private ParticleSystem bearingSmokeVFX;
        private ParticleSystem hydroCavitationVFX;
        private ParticleSystem gasSmokeVFX;

        private Light bearingHeatLight;
        private Material particleMat;

        private TurbineFleetManager fleetManager;

        private void Start()
        {
            fleetManager = FindAnyObjectByType<TurbineFleetManager>();
            CreateParticleMaterial();
            BuildSteamPlumeVFX();
            BuildBearingSmokeVFX();
            BuildHydroCavitationVFX();
            BuildGasSmokeVFX();
        }

        private void CreateParticleMaterial()
        {
            Shader shader = Shader.Find("Mobile/Particles/Additive");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Transparent");

            particleMat = new Material(shader);

            Texture2D softTex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(16, 16);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center) / 16f;
                    float alpha = Mathf.Clamp01(1f - dist);
                    alpha = alpha * alpha * (3f - 2f * alpha); // Smoothstep
                    softTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            softTex.Apply();
            particleMat.mainTexture = softTex;
        }

        private void BuildSteamPlumeVFX()
        {
            GameObject obj = new GameObject("VFX_SteamPlume");
            obj.transform.SetParent(this.transform, false);
            obj.transform.position = new Vector3(-1.5f, 0.5f, 4.6f); // Near Unit 2 Steam chest / seal

            steamPlumeVFX = obj.AddComponent<ParticleSystem>();
            var main = steamPlumeVFX.main;
            main.startLifetime = 1.4f;
            main.startSpeed = 3.5f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.6f);
            main.startColor = new Color(0.95f, 0.95f, 1f, 0.6f);
            main.maxParticles = 300;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.3f; // Steam rises

            var emission = steamPlumeVFX.emission;
            emission.rateOverTime = 0; // Off by default until fault or high load

            var shape = steamPlumeVFX.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 15f;
            shape.radius = 0.12f;

            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.material = particleMat;
        }

        private void BuildBearingSmokeVFX()
        {
            GameObject obj = new GameObject("VFX_BearingFrictionSmoke");
            obj.transform.SetParent(this.transform, false);
            obj.transform.position = new Vector3(-1.5f, 0.1f, 2.55f); // Near Bearing #2

            bearingSmokeVFX = obj.AddComponent<ParticleSystem>();
            var main = bearingSmokeVFX.main;
            main.startLifetime = 1.8f;
            main.startSpeed = 1.2f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.8f);
            main.startColor = new Color(0.35f, 0.35f, 0.35f, 0.75f);
            main.maxParticles = 150;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.2f;

            var emission = bearingSmokeVFX.emission;
            emission.rateOverTime = 0;

            var shape = bearingSmokeVFX.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.2f;

            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.material = particleMat;

            // Glowing hot warning light
            GameObject lightObj = new GameObject("BearingHeatLight");
            lightObj.transform.SetParent(obj.transform, false);
            bearingHeatLight = lightObj.AddComponent<Light>();
            bearingHeatLight.type = LightType.Point;
            bearingHeatLight.color = new Color(1f, 0.25f, 0.05f);
            bearingHeatLight.range = 1.8f;
            bearingHeatLight.intensity = 0f;
        }

        private void BuildHydroCavitationVFX()
        {
            GameObject obj = new GameObject("VFX_HydroCavitation");
            obj.transform.SetParent(this.transform, false);
            obj.transform.position = new Vector3(1.5f, -0.4f, 4.0f); // Under Francis runner

            hydroCavitationVFX = obj.AddComponent<ParticleSystem>();
            var main = hydroCavitationVFX.main;
            main.startLifetime = 0.8f;
            main.startSpeed = 2.5f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.45f);
            main.startColor = new Color(0.7f, 0.9f, 1f, 0.7f); // Water foam
            main.maxParticles = 250;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = hydroCavitationVFX.emission;
            emission.rateOverTime = 0;

            var shape = hydroCavitationVFX.shape;
            shape.shapeType = ParticleSystemShapeType.Donut;
            shape.radius = 0.6f;

            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.material = particleMat;
        }

        private void BuildGasSmokeVFX()
        {
            GameObject obj = new GameObject("VFX_GasTurbineSmoke");
            obj.transform.SetParent(this.transform, false);
            obj.transform.position = new Vector3(-4.5f, 0f, 2.6f); // Behind Jet Turbine

            gasSmokeVFX = obj.AddComponent<ParticleSystem>();
            var main = gasSmokeVFX.main;
            main.startLifetime = 1.5f;
            main.startSpeed = 5.0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.9f);
            main.startColor = new Color(0.2f, 0.2f, 0.22f, 0.8f); // Carbon smoke
            main.maxParticles = 200;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = gasSmokeVFX.emission;
            emission.rateOverTime = 0;

            var shape = gasSmokeVFX.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12f;

            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.material = particleMat;
        }

        private void Update()
        {
            UpdateFaultVFX();
        }

        private void UpdateFaultVFX()
        {
            if (fleetManager == null) return;

            TurbineTelemetry tel = fleetManager.GetActiveTelemetry();
            TurbineAIEngine ai = fleetManager.GetActiveAIEngine();
            int sel = fleetManager.selectedIndex;

            string diag = (ai != null && ai.diagnosedFailureMode != null) ? ai.diagnosedFailureMode : "";

            // 1. Steam Seal Leak Plume
            if (steamPlumeVFX != null)
            {
                var em = steamPlumeVFX.emission;
                bool isSteamLeak = diag.Contains("Seal") || diag.Contains("Labyrinth") || diag.Contains("Bypass") ||
                                   (tel != null && tel.faultPressureDropOffset > 10f);
                em.rateOverTime = isSteamLeak ? 120f : 0f;
            }

            // 2. Bearing Friction Smoke & Thermal Red Glow
            if (bearingSmokeVFX != null)
            {
                var em = bearingSmokeVFX.emission;
                bool isBearingOverheat = diag.Contains("Bearing") || diag.Contains("Spallation") || diag.Contains("Pitting") ||
                                         (tel != null && (tel.bearing2TempC > 85f || tel.gearboxOilTempC > 72f));
                em.rateOverTime = isBearingOverheat ? 65f : 0f;

                if (bearingHeatLight != null)
                {
                    bearingHeatLight.intensity = isBearingOverheat ? (1.5f + Mathf.Sin(Time.time * 6f) * 0.4f) : 0f;
                }
            }

            // 3. Hydro Runner Cavitation Froth
            if (hydroCavitationVFX != null)
            {
                var em = hydroCavitationVFX.emission;
                bool isCavitation = diag.Contains("Cavitation") || (tel != null && tel.cavitationSigma > 0.055f);
                em.rateOverTime = isCavitation ? 140f : 0f;
            }

            // 4. Gas Turbine Combustion Smoke
            if (gasSmokeVFX != null)
            {
                var em = gasSmokeVFX.emission;
                bool isGasFault = diag.Contains("Coking") || diag.Contains("Surge") || diag.Contains("Overheat");
                em.rateOverTime = isGasFault ? 80f : 0f;
            }
        }
    }
}

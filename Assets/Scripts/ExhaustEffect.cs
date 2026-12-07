using UnityEngine;

/// <summary>
/// Creates exhaust particle effects behind the jet turbine.
/// Automatically attaches to the EngineController and scales with RPM.
/// </summary>
public class ExhaustEffect : MonoBehaviour
{
    private EngineController engine;
    private ParticleSystem exhaustParticles;
    private ParticleSystem heatDistortion;
    private Light exhaustGlow;

    [Header("Exhaust Settings")]
    public Color exhaustColorIdle = new Color(0.3f, 0.3f, 0.5f, 0.3f);
    public Color exhaustColorFull = new Color(1f, 0.6f, 0.1f, 0.8f);
    public float maxParticleSpeed = 15f;
    public float maxParticleRate = 200f;

    private void Start()
    {
        engine = GetComponentInParent<EngineController>();
        if (engine == null)
            engine = FindAnyObjectByType<EngineController>();

        if (engine == null)
        {
            Debug.LogWarning("ExhaustEffect: No EngineController found!");
            return;
        }

        CreateExhaustSystem();
        CreateExhaustGlow();
    }

    private void CreateExhaustSystem()
    {
        // Main exhaust particles
        GameObject exhaustObj = new GameObject("ExhaustParticles");
        exhaustObj.transform.SetParent(engine.transform, false);
        exhaustObj.transform.localPosition = new Vector3(0, 0, -1.5f); // Behind the engine
        exhaustObj.transform.localRotation = Quaternion.Euler(0, 180, 0);

        exhaustParticles = exhaustObj.AddComponent<ParticleSystem>();
        var main = exhaustParticles.main;
        main.startLifetime = 0.8f;
        main.startSpeed = 5f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
        main.startColor = exhaustColorIdle;
        main.maxParticles = 500;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = -0.1f;

        var emission = exhaustParticles.emission;
        emission.rateOverTime = 0;

        var shape = exhaustParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 10f;
        shape.radius = 0.2f;

        var colorOverLifetime = exhaustParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0.0f),
                new GradientColorKey(new Color(0.8f, 0.4f, 0.1f), 0.3f),
                new GradientColorKey(new Color(0.3f, 0.3f, 0.3f), 1.0f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0.8f, 0.0f),
                new GradientAlphaKey(0.5f, 0.5f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = exhaustParticles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0f, 0.5f);
        sizeCurve.AddKey(1f, 2f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        // Use soft glowing particle material
        var renderer = exhaustObj.GetComponent<ParticleSystemRenderer>();
        Shader particleShader = Shader.Find("Mobile/Particles/Additive");
        if (particleShader == null) particleShader = Shader.Find("Particles/Standard Unlit");
        if (particleShader == null) particleShader = Shader.Find("Unlit/Transparent");

        Material mat = new Material(particleShader);

        // Generate procedural smooth circular glow texture (replaces pixelated block squares)
        Texture2D softTex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2(16, 16);
        for (int py = 0; py < 32; py++)
        {
            for (int px = 0; px < 32; px++)
            {
                float d = Vector2.Distance(new Vector2(px, py), center) / 16f;
                float a = Mathf.Clamp01(1f - d);
                a = a * a; // Smooth quadratic falloff
                softTex.SetPixel(px, py, new Color(1f, 1f, 1f, a));
            }
        }
        softTex.Apply();

        mat.mainTexture = softTex;
        mat.color = Color.white;
        renderer.material = mat;
    }

    private void CreateExhaustGlow()
    {
        GameObject glowObj = new GameObject("ExhaustGlow");
        glowObj.transform.SetParent(engine.transform, false);
        glowObj.transform.localPosition = new Vector3(0, 0, -1.2f);

        exhaustGlow = glowObj.AddComponent<Light>();
        exhaustGlow.type = LightType.Point;
        exhaustGlow.color = new Color(1f, 0.5f, 0.1f);
        exhaustGlow.intensity = 0f;
        exhaustGlow.range = 3f;
    }

    private void Update()
    {
        if (engine == null || exhaustParticles == null) return;

        float rpmPct = engine.RPMPercent;

        // Scale emission with RPM
        var emission = exhaustParticles.emission;
        emission.rateOverTime = rpmPct * maxParticleRate;

        // Scale speed with RPM
        var main = exhaustParticles.main;
        main.startSpeed = Mathf.Lerp(2f, maxParticleSpeed, rpmPct);

        // Color shifts from blue-ish to orange with throttle
        main.startColor = Color.Lerp(exhaustColorIdle, exhaustColorFull, rpmPct);

        // Scale glow
        if (exhaustGlow != null)
        {
            exhaustGlow.intensity = rpmPct * 3f;
            exhaustGlow.color = Color.Lerp(new Color(0.3f, 0.3f, 1f), new Color(1f, 0.5f, 0.1f), rpmPct);
        }
    }
}

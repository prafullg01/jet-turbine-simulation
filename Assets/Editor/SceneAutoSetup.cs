#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using DigitalTwin;

/// <summary>
/// Editor script that configures 4 Distinct Real-Life Industrial Turbine Archetypes:
/// 1. Gas Turbine (Aviation / Aero-Derivative Turbofan)
/// 2. Industrial Steam Turbine (Supercritical Power Plant)
/// 3. Hydroelectric Turbine (Francis Dam Water Runner)
/// 4. Utility Wind Turbine (5.0 MW Clean Energy HAWT)
/// Automatically initializes the scene, configures physics, telemetry, AI, and saves Main.unity.
/// </summary>
[InitializeOnLoad]
public class SceneAutoSetup
{
    static SceneAutoSetup()
    {
        EditorApplication.delayCall += CheckAndAutoSetup;
    }

    private static void CheckAndAutoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        // Check if the other real-life turbines are already in the open scene
        GameObject steamCheck = GameObject.Find("Unit2_Steam_Turbine");
        GameObject hydroCheck = GameObject.Find("Unit3_Hydro_Turbine");
        GameObject windCheck = GameObject.Find("Unit4_Wind_Turbine");

        if (steamCheck == null || hydroCheck == null || windCheck == null)
        {
            Debug.Log("[SceneAutoSetup] Real-life turbines missing from scene. Auto-configuring 4-Turbine Fleet...");
            Setup();
        }
    }

    [MenuItem("Tools/Setup Real-Life 4 Turbines Fleet")]
    public static void Setup()
    {
        Debug.Log("[SceneAutoSetup] Setting up 4 Real-Life Industrial Turbines...");

        string scenePath = "Assets/Scenes/Main.unity";
        if (!System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath, "../", scenePath)))
        {
            scenePath = "Assets/Scenes/JetEngine.unity";
        }

        Scene scene = EditorSceneManager.GetActiveScene();
        if (scene.path != scenePath && !string.IsNullOrEmpty(scenePath))
        {
            scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        }

        // 1. Find existing Jet Turbine
        GameObject jetTurbine = null;
        foreach (GameObject rootObj in scene.GetRootGameObjects())
        {
            jetTurbine = FindChildRecursive(rootObj.transform, "Jet Turbine");
            if (jetTurbine == null) jetTurbine = FindChildRecursive(rootObj.transform, "Unit1_Gas_Turbine");
            if (jetTurbine == null) jetTurbine = FindChildRecursive(rootObj.transform, "JetTurbine");
            if (jetTurbine != null) break;
        }

        if (jetTurbine == null)
        {
            string[] prefabGuids = AssetDatabase.FindAssets("Jet Turbine t:Prefab");
            if (prefabGuids.Length > 0)
            {
                string pPath = AssetDatabase.GUIDToAssetPath(prefabGuids[0]);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(pPath);
                if (prefab != null)
                {
                    jetTurbine = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                }
            }
        }

        // Align Unit 1: Gas Turbine (Jet Turbofan) at X = -4.5
        if (jetTurbine != null)
        {
            jetTurbine.name = "Unit1_Gas_Turbine";
            jetTurbine.transform.position = new Vector3(-4.5f, 0f, 4.0f);
            jetTurbine.transform.rotation = Quaternion.Euler(0, -90f, 0);
            jetTurbine.SetActive(true);

            EngineController ec = jetTurbine.GetComponent<EngineController>();
            if (ec == null) ec = jetTurbine.AddComponent<EngineController>();
            ec.throttle = 0.75f;

            AudioSource audioSrc = jetTurbine.GetComponent<AudioSource>();
            if (audioSrc == null) audioSrc = jetTurbine.AddComponent<AudioSource>();
            audioSrc.loop = true;
            audioSrc.playOnAwake = false;
            audioSrc.spatialBlend = 0.5f;

            string[] audioGuids = AssetDatabase.FindAssets("Jet Plane t:AudioClip");
            if (audioGuids.Length > 0)
            {
                string audioPath = AssetDatabase.GUIDToAssetPath(audioGuids[0]);
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(audioPath);
                if (clip != null) audioSrc.clip = clip;
            }
            ec.engineAudio = audioSrc;

            if (jetTurbine.GetComponent<ExhaustEffect>() == null)
                jetTurbine.AddComponent<ExhaustEffect>();

            ConfigureTurbine(jetTurbine, 0, RealTurbineType.GasTurbine_JetAero, "Gas Turbine (Jet Turbofan)");
        }

        // Shared materials
        Material bodyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Assets/Jet Engine/materials/metal_darker_2.mat");
        Material accentMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Assets/Jet Engine/materials/metal_brighter_4.mat");

        // 2. Unit 2: Industrial Steam Turbine at X = -1.5
        GameObject steamTurbine = GameObject.Find("Unit2_Steam_Turbine");
        if (steamTurbine == null)
        {
            steamTurbine = RealTurbineModelGenerator.BuildSteamTurbine(null, new Vector3(-1.5f, 0f, 4.0f), bodyMat, accentMat);
            steamTurbine.name = "Unit2_Steam_Turbine";
        }
        else
        {
            steamTurbine.transform.position = new Vector3(-1.5f, 0f, 4.0f);
        }
        ConfigureTurbine(steamTurbine, 1, RealTurbineType.SteamTurbine_PowerPlant, "Industrial Steam Turbine");

        // 3. Unit 3: Hydroelectric Turbine at X = +1.5
        GameObject hydroTurbine = GameObject.Find("Unit3_Hydro_Turbine");
        if (hydroTurbine == null)
        {
            hydroTurbine = RealTurbineModelGenerator.BuildHydroTurbine(null, new Vector3(1.5f, 0f, 4.0f), bodyMat, accentMat);
            hydroTurbine.name = "Unit3_Hydro_Turbine";
        }
        else
        {
            hydroTurbine.transform.position = new Vector3(1.5f, 0f, 4.0f);
        }
        ConfigureTurbine(hydroTurbine, 2, RealTurbineType.HydroTurbine_Francis, "Hydroelectric Turbine (Francis)");

        // 4. Unit 4: Utility Wind Turbine at X = +4.5
        GameObject windTurbine = GameObject.Find("Unit4_Wind_Turbine");
        if (windTurbine == null)
        {
            windTurbine = RealTurbineModelGenerator.BuildWindTurbine(null, new Vector3(4.5f, 0f, 4.0f), bodyMat, accentMat);
            windTurbine.name = "Unit4_Wind_Turbine";
        }
        else
        {
            windTurbine.transform.position = new Vector3(4.5f, 0f, 4.0f);
        }
        ConfigureTurbine(windTurbine, 3, RealTurbineType.WindTurbine_HAWT, "5.0 MW Utility Wind Turbine");

        // 5. Fleet Center Pivot for Orbit Camera
        GameObject centerPivot = GameObject.Find("Fleet_Center_Pivot");
        if (centerPivot == null)
        {
            centerPivot = new GameObject("Fleet_Center_Pivot");
        }
        centerPivot.transform.position = new Vector3(0f, 0.4f, 4.0f);

        // 6. Camera Setup
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            OrbitCamera orbit = mainCam.GetComponent<OrbitCamera>();
            if (orbit == null) orbit = mainCam.gameObject.AddComponent<OrbitCamera>();
            orbit.target = centerPivot.transform;
            orbit.distance = 11.5f;
            orbit.minDistance = 1.5f;
            orbit.maxDistance = 30.0f;

            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.06f, 0.08f, 0.12f);
        }

        // 7. GameManager & FleetManager
        GameObject gm = GameObject.Find("GameManager");
        if (gm == null) gm = new GameObject("GameManager");

        TurbineFleetManager fleet = gm.GetComponent<TurbineFleetManager>();
        if (fleet == null) fleet = gm.AddComponent<TurbineFleetManager>();
        fleet.turbineUnits.Clear();
        if (jetTurbine != null) fleet.turbineUnits.Add(jetTurbine);
        fleet.turbineUnits.Add(steamTurbine);
        fleet.turbineUnits.Add(hydroTurbine);
        fleet.turbineUnits.Add(windTurbine);

        if (gm.GetComponent<TurbineDigitalTwinUI>() == null)
            gm.AddComponent<TurbineDigitalTwinUI>();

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

        if (gm.GetComponent<EnsureEventSystem>() == null)
            gm.AddComponent<EnsureEventSystem>();

        // 8. Directional Light
        Light dirLight = Object.FindFirstObjectByType<Light>();
        if (dirLight != null)
        {
            dirLight.intensity = 1.6f;
            dirLight.color = new Color(1f, 0.96f, 0.92f);
            dirLight.shadows = LightShadows.Soft;
            dirLight.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
        }

        // 9. Hide Legacy UI
        GameObject oldCanvas = GameObject.Find("Canvas");
        if (oldCanvas != null && oldCanvas.name == "Canvas")
        {
            oldCanvas.SetActive(false);
        }
        GameObject oldHUD = GameObject.Find("EngineHUD_Canvas");
        if (oldHUD != null)
        {
            oldHUD.SetActive(false);
        }

        // 10. Save Scene
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[SceneAutoSetup] SUCCESS: All 4 Real-Life Turbines configured and saved into Main.unity!");
    }

    private static void ConfigureTurbine(GameObject unit, int index, RealTurbineType type, string name)
    {
        unit.SetActive(true);

        TurbineTelemetry tel = unit.GetComponent<TurbineTelemetry>();
        if (tel == null) tel = unit.AddComponent<TurbineTelemetry>();
        tel.turbineType = type;
        tel.turbineName = name;
        tel.unitIdentifier = $"Unit {index + 1} - {name}";
        tel.ConfigureTurbineTypeDefaults();

        TurbineAIEngine ai = unit.GetComponent<TurbineAIEngine>();
        if (ai == null) ai = unit.AddComponent<TurbineAIEngine>();

        TurbineFaultInjector fi = unit.GetComponent<TurbineFaultInjector>();
        if (fi == null) fi = unit.AddComponent<TurbineFaultInjector>();

        ARMaintenanceAssistant asst = unit.GetComponent<ARMaintenanceAssistant>();
        if (asst == null) asst = unit.AddComponent<ARMaintenanceAssistant>();
        asst.InitializeProcedureForTurbineType();

        TurbineDigitalTwinSetup.SetupSpatialHotspots(unit, type);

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

    private static GameObject FindChildRecursive(Transform parent, string name)
    {
        if (parent.name.Contains(name)) return parent.gameObject;
        foreach (Transform child in parent)
        {
            GameObject found = FindChildRecursive(child, name);
            if (found != null) return found;
        }
        return null;
    }
}
#endif

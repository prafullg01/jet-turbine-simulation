using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Implements FLIR Thermal Infrared Heatmap vision for all 4 turbines.
    /// False-colors 3D assemblies based on thermodynamic and mechanical temperatures
    /// (Blue: 15-30°C, Green: 40-60°C, Amber: 70-95°C, Red-White: 500-1400°C).
    /// Highlights thermal anomalies, bearing hot spots, and insulation breaches in real time.
    /// </summary>
    public class TurbineThermalVision : MonoBehaviour
    {
        public bool isThermalModeActive = false;

        private struct SavedMaterialInfo
        {
            public MeshRenderer renderer;
            public Material originalMaterial;
            public Color originalColor;
        }

        private List<SavedMaterialInfo> savedMaterials = new List<SavedMaterialInfo>();
        private Dictionary<MeshRenderer, Material> thermalMaterials = new Dictionary<MeshRenderer, Material>();

        private Shader unlitShader;
        private TurbineFleetManager fleetManager;

        private void Start()
        {
            fleetManager = FindAnyObjectByType<TurbineFleetManager>();
            unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlitShader == null) unlitShader = Shader.Find("Mobile/Unlit");
            if (unlitShader == null) unlitShader = Shader.Find("Unlit/Color");
            if (unlitShader == null) unlitShader = Shader.Find("Standard");
        }

        public void ToggleThermalMode()
        {
            isThermalModeActive = !isThermalModeActive;

            if (isThermalModeActive)
            {
                CaptureAndApplyThermal();
            }
            else
            {
                RestoreOriginalMaterials();
            }
        }

        private void CaptureAndApplyThermal()
        {
            savedMaterials.Clear();
            thermalMaterials.Clear();

            MeshRenderer[] renderers = FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            foreach (MeshRenderer mr in renderers)
            {
                // Skip UI and Hotspots
                if (mr.name.Contains("Beacon") || mr.name.Contains("Pointer") || mr.transform.root.name.Contains("Canvas"))
                    continue;

                SavedMaterialInfo info = new SavedMaterialInfo
                {
                    renderer = mr,
                    originalMaterial = mr.sharedMaterial,
                    originalColor = mr.sharedMaterial != null && mr.sharedMaterial.HasProperty("_Color") ? mr.sharedMaterial.color : Color.white
                };
                savedMaterials.Add(info);

                Material thMat = new Material(unlitShader);
                mr.material = thMat;
                thermalMaterials[mr] = thMat;
            }

            UpdateThermalColors();
        }

        private void RestoreOriginalMaterials()
        {
            foreach (var info in savedMaterials)
            {
                if (info.renderer != null && info.originalMaterial != null)
                {
                    info.renderer.material = info.originalMaterial;
                }
            }
            savedMaterials.Clear();
            thermalMaterials.Clear();
        }

        private void Update()
        {
            if (isThermalModeActive)
            {
                UpdateThermalColors();
            }
        }

        private void UpdateThermalColors()
        {
            TurbineTelemetry tel = (fleetManager != null) ? fleetManager.GetActiveTelemetry() : null;
            if (tel == null) tel = FindAnyObjectByType<TurbineTelemetry>();

            float b1Temp = (tel != null) ? tel.bearing1TempC : 65f;
            float b2Temp = (tel != null) ? tel.bearing2TempC : 72f;

            foreach (var kvp in thermalMaterials)
            {
                MeshRenderer mr = kvp.Key;
                Material mat = kvp.Value;
                if (mr == null || mat == null) continue;

                string n = mr.name.ToLower();
                Color c = Color.blue;

                // Determine thermal temperature classification
                if (n.Contains("combustion") || n.Contains("combustor") || n.Contains("flame"))
                {
                    // 1200 - 1400°C: Incandescent White-Hot
                    c = new Color(1.0f, 0.98f, 0.85f);
                }
                else if (n.Contains("hpt") || n.Contains("tit") || n.Contains("steam_chest") || n.Contains("governor"))
                {
                    // 500 - 1100°C: Blazing Red-Orange
                    c = new Color(1.0f, 0.35f, 0.05f);
                }
                else if (n.Contains("bearing_2") || n.Contains("thrust"))
                {
                    // Bearing #2: 70 - 100°C: Green to Glowing Red if faulty
                    c = (b2Temp > 85f) ? new Color(1.0f, 0.15f, 0.15f) : (b2Temp > 75f) ? new Color(1.0f, 0.75f, 0.1f) : new Color(0.2f, 0.9f, 0.3f);
                }
                else if (n.Contains("bearing_1") || n.Contains("journal"))
                {
                    // Bearing #1: 65 - 85°C: Green-Yellow
                    c = (b1Temp > 80f) ? new Color(1.0f, 0.65f, 0.1f) : new Color(0.2f, 0.85f, 0.4f);
                }
                else if (n.Contains("gearbox") || n.Contains("nacelle"))
                {
                    // Gearbox: 60 - 80°C
                    float gTemp = (tel != null) ? tel.gearboxOilTempC : 64f;
                    c = (gTemp > 72f) ? new Color(1.0f, 0.2f, 0.1f) : new Color(0.9f, 0.8f, 0.15f);
                }
                else if (n.Contains("casing") || n.Contains("disc") || n.Contains("rotor") || n.Contains("lpt"))
                {
                    // Warm steel casing: 100 - 300°C: Orange-Amber
                    c = new Color(0.85f, 0.5f, 0.1f);
                }
                else if (n.Contains("scroll") || n.Contains("penstock") || n.Contains("runner") || n.Contains("pit"))
                {
                    // Hydro water path: 15 - 25°C: Deep cold blue/cyan
                    c = new Color(0.05f, 0.45f, 0.85f);
                }
                else if (n.Contains("tower") || n.Contains("bedplate") || n.Contains("foundation") || n.Contains("blade"))
                {
                    // Ambient cool structure: 20°C: Deep navy blue
                    c = new Color(0.05f, 0.15f, 0.45f);
                }
                else
                {
                    c = new Color(0.1f, 0.3f, 0.6f);
                }

                mat.color = c;
            }
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace DigitalTwin
{
    /// <summary>
    /// In-world 3D floating holographic billboard tag hovering above each turbine.
    /// Displays Unit Name, Live Power (MW), and Health status in 3D world space.
    /// Clicking/tapping the tag selects the turbine for detailed monitoring.
    /// </summary>
    public class TurbineBillboardTag : MonoBehaviour
    {
        public int turbineIndex = 0;
        public TurbineTelemetry telemetry;
        public TurbineAIEngine aiEngine;

        private GameObject canvasObj;
        private Text titleText;
        private Text statusText;
        private Image background;
        private Camera targetCamera;

        private readonly Color colGreen = new Color(0.1f, 0.45f, 0.2f, 0.85f);
        private readonly Color colYellow = new Color(0.5f, 0.4f, 0.05f, 0.85f);
        private readonly Color colRed = new Color(0.6f, 0.12f, 0.12f, 0.9f);

        private void Start()
        {
            targetCamera = Camera.main;
            if (telemetry == null) telemetry = GetComponentInParent<TurbineTelemetry>();
            if (aiEngine == null) aiEngine = GetComponentInParent<TurbineAIEngine>();

            CreateWorldCanvas();
        }

        private void CreateWorldCanvas()
        {
            float tagY = (telemetry != null && telemetry.turbineType == RealTurbineType.WindTurbine_HAWT) ? 3.2f : 1.4f;

            canvasObj = new GameObject("BillboardCanvas");
            canvasObj.transform.SetParent(this.transform, false);
            canvasObj.transform.localPosition = new Vector3(0, tagY, 0);

            Canvas c = canvasObj.AddComponent<Canvas>();
            c.renderMode = RenderMode.WorldSpace;
            c.sortingOrder = 50;

            RectTransform rt = canvasObj.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(300, 90);
            rt.localScale = Vector3.one * 0.005f; // Scale down for 3D world space

            canvasObj.AddComponent<CanvasScaler>();

            // Background Image
            GameObject bgObj = new GameObject("TagBackground");
            bgObj.transform.SetParent(canvasObj.transform, false);
            RectTransform bgRt = bgObj.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            background = bgObj.AddComponent<Image>();
            background.color = colGreen;

            // Load Font
            Font font = null;
            try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch {}
            if (font == null) { try { font = Font.CreateDynamicFontFromOSFont("Arial", 16); } catch {} }

            // Title Text
            GameObject titleObj = new GameObject("TagTitle");
            titleObj.transform.SetParent(bgObj.transform, false);
            RectTransform titleRt = titleObj.AddComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0, 16);
            titleRt.sizeDelta = new Vector2(280, 36);
            titleText = titleObj.AddComponent<Text>();
            titleText.font = font;
            titleText.fontSize = 20;
            titleText.fontStyle = FontStyle.Bold;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = Color.white;
            titleText.text = (telemetry != null) ? telemetry.unitIdentifier.ToUpper() : "TURBINE UNIT";

            // Status & Power Text
            GameObject statusObj = new GameObject("TagStatus");
            statusObj.transform.SetParent(bgObj.transform, false);
            RectTransform statusRt = statusObj.AddComponent<RectTransform>();
            statusRt.anchoredPosition = new Vector2(0, -18);
            statusRt.sizeDelta = new Vector2(280, 30);
            statusText = statusObj.AddComponent<Text>();
            statusText.font = font;
            statusText.fontSize = 15;
            statusText.fontStyle = FontStyle.Bold;
            statusText.alignment = TextAnchor.MiddleCenter;
            statusText.color = Color.cyan;
            statusText.text = "PWR: 0.0 MW | HEALTH: 100%";

            // Add box collider for 3D selection click
            BoxCollider bc = gameObject.AddComponent<BoxCollider>();
            bc.center = new Vector3(0, tagY, 0);
            bc.size = new Vector3(1.5f, 0.5f, 0.1f);
        }

        private void LateUpdate()
        {
            if (canvasObj == null) return;

            // Billboard towards active camera
            if (targetCamera == null) targetCamera = Camera.main;
            if (targetCamera != null)
            {
                canvasObj.transform.rotation = targetCamera.transform.rotation;
            }

            // Update live metrics
            if (telemetry != null && statusText != null)
            {
                float mw = telemetry.powerOutputMW;
                float health = (aiEngine != null) ? aiEngine.overallHealthIndex : 98f;
                string status = (aiEngine != null) ? aiEngine.healthStatus.ToString().ToUpper() : "OPTIMAL";

                statusText.text = $"PWR: {mw:F1} MW | {health:F0}% ({status})";

                if (aiEngine != null && background != null)
                {
                    switch (aiEngine.healthStatus)
                    {
                        case HealthStatus.Optimal:
                        case HealthStatus.Good:
                            background.color = colGreen;
                            break;
                        case HealthStatus.Advisory:
                            background.color = colYellow;
                            break;
                        case HealthStatus.CriticalAlert:
                        case HealthStatus.EmergencyTrip:
                            background.color = colRed;
                            break;
                    }
                }
            }
        }

        private void OnMouseDown()
        {
            TurbineFleetManager fleet = FindAnyObjectByType<TurbineFleetManager>();
            if (fleet != null)
            {
                fleet.SelectTurbine(turbineIndex);
            }
        }
    }
}

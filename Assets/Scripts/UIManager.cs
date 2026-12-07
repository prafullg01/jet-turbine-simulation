using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Auto-creates a full HUD with throttle slider, RPM gauge, thrust, EGT, and fuel flow.
/// Attach to any GameObject in the scene — it builds the entire Canvas at runtime.
/// </summary>
public class UIManager : MonoBehaviour
{
    private EngineController engine;
    private Canvas canvas;
    private Slider throttleSlider;
    private Text rpmText;
    private Text thrustText;
    private Text egtText;
    private Text fuelText;
    private Text statusText;
    private Image rpmBar;
    private Image egtBar;

    // Colors
    private Color normalColor = new Color(0.2f, 0.8f, 0.2f);
    private Color warningColor = new Color(1f, 0.8f, 0f);
    private Color dangerColor = new Color(1f, 0.2f, 0.2f);

    private void Start()
    {
        engine = FindObjectOfType<EngineController>();
        if (engine == null)
        {
            Debug.LogWarning("UIManager: No EngineController found in scene!");
            return;
        }

        CreateUI();
    }

    private void CreateUI()
    {
        // --- Canvas ---
        GameObject canvasObj = new GameObject("EngineHUD_Canvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // --- Left Panel (Gauges) ---
        GameObject leftPanel = CreatePanel(canvasObj, "LeftPanel",
            new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f),
            new Vector2(10, -100), new Vector2(280, 350));
        AddPanelBackground(leftPanel, new Color(0, 0, 0, 0.7f));

        // Title
        CreateText(leftPanel, "Title", "JET TURBINE SIM", 20, FontStyle.Bold,
            new Vector2(10, -10), new Vector2(260, 35), TextAnchor.MiddleCenter, Color.cyan);

        // RPM Display
        CreateText(leftPanel, "RPMLabel", "RPM", 12, FontStyle.Normal,
            new Vector2(10, -50), new Vector2(60, 25), TextAnchor.MiddleLeft, Color.gray);
        rpmText = CreateText(leftPanel, "RPMValue", "0", 18, FontStyle.Bold,
            new Vector2(70, -50), new Vector2(190, 25), TextAnchor.MiddleRight, normalColor);
        rpmBar = CreateProgressBar(leftPanel, "RPMBar",
            new Vector2(10, -75), new Vector2(260, 12), normalColor);

        // Thrust
        CreateText(leftPanel, "ThrustLabel", "THRUST", 12, FontStyle.Normal,
            new Vector2(10, -95), new Vector2(80, 25), TextAnchor.MiddleLeft, Color.gray);
        thrustText = CreateText(leftPanel, "ThrustValue", "0 kN", 16, FontStyle.Bold,
            new Vector2(90, -95), new Vector2(170, 25), TextAnchor.MiddleRight, Color.white);

        // EGT
        CreateText(leftPanel, "EGTLabel", "EGT", 12, FontStyle.Normal,
            new Vector2(10, -125), new Vector2(60, 25), TextAnchor.MiddleLeft, Color.gray);
        egtText = CreateText(leftPanel, "EGTValue", "25°C", 16, FontStyle.Bold,
            new Vector2(70, -125), new Vector2(190, 25), TextAnchor.MiddleRight, Color.white);
        egtBar = CreateProgressBar(leftPanel, "EGTBar",
            new Vector2(10, -150), new Vector2(260, 12), normalColor);

        // Fuel Flow
        CreateText(leftPanel, "FuelLabel", "FUEL FLOW", 12, FontStyle.Normal,
            new Vector2(10, -170), new Vector2(100, 25), TextAnchor.MiddleLeft, Color.gray);
        fuelText = CreateText(leftPanel, "FuelValue", "0 kg/h", 16, FontStyle.Bold,
            new Vector2(110, -170), new Vector2(150, 25), TextAnchor.MiddleRight, Color.white);

        // Status
        statusText = CreateText(leftPanel, "Status", "ENGINE RUNNING", 14, FontStyle.Bold,
            new Vector2(10, -200), new Vector2(260, 30), TextAnchor.MiddleCenter, normalColor);

        // --- Right Panel (Throttle) ---
        GameObject rightPanel = CreatePanel(canvasObj, "RightPanel",
            new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f),
            new Vector2(-80, -50), new Vector2(60, 300));
        AddPanelBackground(rightPanel, new Color(0, 0, 0, 0.7f));

        // Throttle label
        CreateText(rightPanel, "ThrottleLabel", "THR", 12, FontStyle.Bold,
            new Vector2(5, -5), new Vector2(50, 25), TextAnchor.MiddleCenter, Color.cyan);

        // Throttle slider (vertical)
        GameObject sliderObj = new GameObject("ThrottleSlider");
        sliderObj.transform.SetParent(rightPanel.transform, false);
        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchoredPosition = new Vector2(0, -30);
        sliderRect.sizeDelta = new Vector2(40, 230);

        // Slider background
        GameObject sliderBg = new GameObject("Background");
        sliderBg.transform.SetParent(sliderObj.transform, false);
        Image bgImg = sliderBg.AddComponent<Image>();
        bgImg.color = new Color(0.2f, 0.2f, 0.2f);
        RectTransform bgRect = sliderBg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Fill area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0.15f, 0.05f);
        fillAreaRect.anchorMax = new Vector2(0.85f, 0.95f);
        fillAreaRect.sizeDelta = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(1f, 0.5f, 0f);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        // Handle area
        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform handleAreaRect = handleArea.AddComponent<RectTransform>();
        handleAreaRect.anchorMin = new Vector2(0f, 0.05f);
        handleAreaRect.anchorMax = new Vector2(1f, 0.95f);
        handleAreaRect.sizeDelta = Vector2.zero;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(50, 20);

        throttleSlider = sliderObj.AddComponent<Slider>();
        throttleSlider.direction = Slider.Direction.BottomToTop;
        throttleSlider.minValue = 0f;
        throttleSlider.maxValue = 1f;
        throttleSlider.value = 0f;
        throttleSlider.fillRect = fillRect;
        throttleSlider.handleRect = handleRect;
        throttleSlider.targetGraphic = handleImg;
        throttleSlider.onValueChanged.AddListener(engine.SetThrottle);

        // --- Bottom instruction text ---
        CreateText(canvasObj, "InstructionText", "↑↓ Keys or drag throttle slider  |  Tap to toggle parts",
            14, FontStyle.Italic,
            new Vector2(0, 20), new Vector2(600, 30), TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.5f),
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0));
    }

    private void Update()
    {
        if (engine == null) return;

        // Update RPM
        rpmText.text = Mathf.RoundToInt(engine.currentRPM).ToString("N0");
        float rpmPct = engine.RPMPercent;
        rpmBar.fillAmount = rpmPct;
        rpmBar.color = rpmPct > 0.9f ? dangerColor : (rpmPct > 0.7f ? warningColor : normalColor);

        // Update Thrust
        thrustText.text = engine.currentThrust.ToString("F1") + " kN";

        // Update EGT
        egtText.text = Mathf.RoundToInt(engine.currentEGT) + "°C";
        float egtPct = engine.EGTPercent;
        egtBar.fillAmount = egtPct;
        egtBar.color = egtPct > 0.85f ? dangerColor : (egtPct > 0.65f ? warningColor : normalColor);

        // Update Fuel
        fuelText.text = Mathf.RoundToInt(engine.currentFuelFlow) + " kg/h";

        // Status
        if (engine.currentRPM < 100)
        {
            statusText.text = "ENGINE OFF";
            statusText.color = dangerColor;
        }
        else if (engine.throttle < 0.05f)
        {
            statusText.text = "IDLE";
            statusText.color = warningColor;
        }
        else if (engine.throttle > 0.9f)
        {
            statusText.text = "FULL POWER";
            statusText.color = dangerColor;
        }
        else
        {
            statusText.text = "ENGINE RUNNING";
            statusText.color = normalColor;
        }

        // Sync slider with keyboard input
        if (throttleSlider != null)
            throttleSlider.SetValueWithoutNotify(engine.throttle);
    }

    // --- UI Helper Methods ---

    private GameObject CreatePanel(GameObject parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 position, Vector2 size)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent.transform, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return panel;
    }

    private void AddPanelBackground(GameObject panel, Color color)
    {
        Image bg = panel.AddComponent<Image>();
        bg.color = color;
    }

    private Text CreateText(GameObject parent, string name, string content,
        int fontSize, FontStyle style, Vector2 position, Vector2 size,
        TextAnchor alignment, Color color,
        Vector2? anchorMin = null, Vector2? anchorMax = null, Vector2? pivot = null)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent.transform, false);
        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin ?? new Vector2(0, 1);
        rect.anchorMax = anchorMax ?? new Vector2(0, 1);
        rect.pivot = pivot ?? new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObj.AddComponent<Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = color;
        try
        {
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        catch {}
        if (text.font == null)
        {
            try { text.font = Font.CreateDynamicFontFromOSFont("Arial", fontSize); } catch {}
        }
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private Image CreateProgressBar(GameObject parent, string name,
        Vector2 position, Vector2 size, Color fillColor)
    {
        GameObject barBg = new GameObject(name + "_Bg");
        barBg.transform.SetParent(parent.transform, false);
        RectTransform bgRect = barBg.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 1);
        bgRect.anchorMax = new Vector2(0, 1);
        bgRect.pivot = new Vector2(0, 1);
        bgRect.anchoredPosition = position;
        bgRect.sizeDelta = size;
        Image bgImg = barBg.AddComponent<Image>();
        bgImg.color = new Color(0.15f, 0.15f, 0.15f);

        GameObject barFill = new GameObject(name + "_Fill");
        barFill.transform.SetParent(barBg.transform, false);
        RectTransform fillRect = barFill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        fillRect.pivot = new Vector2(0, 0.5f);
        Image fillImg = barFill.AddComponent<Image>();
        fillImg.color = fillColor;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 0f;

        return fillImg;
    }
}

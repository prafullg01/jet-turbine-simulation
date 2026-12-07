using System;
using UnityEngine;
using UnityEngine.UI;

namespace DigitalTwin
{
    /// <summary>
    /// Interactive Cyber-Physical HUD for 4 Distinct Real-Life Turbine Systems:
    /// - Gas Turbine (Aviation / Industrial Jet)
    /// - Steam Turbine (Supercritical Power Plant)
    /// - Hydro Turbine (Dam Francis Runner)
    /// - Wind Turbine (5MW Utility HAWT)
    /// Supports comparative multi-turbine overview and deep-dive engineering telemetry.
    /// </summary>
    public class TurbineDigitalTwinUI : MonoBehaviour
    {
        private TurbineFleetManager fleetManager;
        private TurbineTelemetry telemetry;
        private TurbineAIEngine aiEngine;
        private TurbineFaultInjector faultInjector;
        private ARMaintenanceAssistant maintenanceAssistant;
        private EngineController engineController;

        private Canvas canvas;
        private Font uiFont;

        // Header Elements
        private Text headerTitleText;
        private Text healthBadgeText;
        private Image healthBadgeBg;

        // Top AI Strip Elements
        private Text aiTagText;
        private Text aiSummaryText;
        private Text aiRulText;
        private Text aiActionText;

        // Left Telemetry Panel Elements
        private Text leftPanelTitle;
        private Text row1_Lbl, row1_Val;
        private Text row2_Lbl, row2_Val;
        private Text row3_Lbl, row3_Val;
        private Text row4_Lbl, row4_Val;
        private Text row5_Lbl, row5_Val;
        private Text row6_Lbl, row6_Val;
        private Text row7_Lbl, row7_Val;
        private Text row8_Lbl, row8_Val;
        private Text row9_Lbl, row9_Val;
        private Text row10_Lbl, row10_Val;
        private Text isoNoteText;

        // Right Controls Panel Elements
        private Text rightPanelTitle;
        private GameObject btnNominal, btnFault1, btnFault2, btnFault3, btnToggleAR;
        private Text btnNominalText, btnFault1Text, btnFault2Text, btnFault3Text;
        private Text throttleValText;

        // AR Maintenance Panel References
        private GameObject arMaintenancePanel;
        private Text arStepTitleText;
        private Text arInstructionText;
        private Text arSafetyText;
        private Text arToolsText;
        private Text arProgressText;

        // Hotspot Inspection Popup
        private GameObject inspectionPopup;
        private Text inspectionText;

        // Navigation Tab Buttons for 4 Real-Life Turbines
        private Image tabFleetImg, tabGasImg, tabSteamImg, tabHydroImg, tabWindImg;

        // Colors
        private readonly Color colGreen = new Color(0.15f, 0.95f, 0.45f);
        private readonly Color colYellow = new Color(1.0f, 0.85f, 0.15f);
        private readonly Color colOrange = new Color(1.0f, 0.55f, 0.15f);
        private readonly Color colRed = new Color(1.0f, 0.22f, 0.22f);
        private readonly Color colCyan = new Color(0.2f, 0.85f, 1.0f);
        private readonly Color panelBgCol = new Color(0.04f, 0.07f, 0.12f, 0.92f);
        private readonly Color tabActiveCol = new Color(0.15f, 0.45f, 0.75f, 0.95f);
        private readonly Color tabInactiveCol = new Color(0.08f, 0.12f, 0.18f, 0.85f);

        private void Start()
        {
            fleetManager = FindAnyObjectByType<TurbineFleetManager>();
            if (fleetManager == null)
            {
                GameObject gm = GameObject.Find("GameManager");
                if (gm == null) gm = gameObject;
                fleetManager = gm.GetComponent<TurbineFleetManager>();
                if (fleetManager == null) fleetManager = gm.AddComponent<TurbineFleetManager>();
                fleetManager.SetupFleet();
            }
            UpdateActiveReferences();

            // Hide legacy canvases
            GameObject basicCanvas = GameObject.Find("EngineHUD_Canvas");
            if (basicCanvas != null) basicCanvas.SetActive(false);
            GameObject oldCanvas = GameObject.Find("Canvas");
            if (oldCanvas != null && oldCanvas.name == "Canvas") oldCanvas.SetActive(false);

            LoadFont();
            BuildDigitalTwinUI();
        }

        private void UpdateActiveReferences()
        {
            if (fleetManager != null)
            {
                telemetry = fleetManager.GetActiveTelemetry();
                aiEngine = fleetManager.GetActiveAIEngine();
                faultInjector = fleetManager.GetActiveFaultInjector();
                engineController = fleetManager.GetActiveEngineController();
                maintenanceAssistant = fleetManager.GetActiveMaintenanceAssistant();
            }
            else
            {
                telemetry = FindAnyObjectByType<TurbineTelemetry>();
                aiEngine = FindAnyObjectByType<TurbineAIEngine>();
                faultInjector = FindAnyObjectByType<TurbineFaultInjector>();
                engineController = FindAnyObjectByType<EngineController>();
                maintenanceAssistant = FindAnyObjectByType<ARMaintenanceAssistant>();
            }
        }

        private void LoadFont()
        {
            try { uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch {}
            if (uiFont == null) { try { uiFont = Font.CreateDynamicFontFromOSFont("Arial", 14); } catch {} }
            if (uiFont == null) { try { uiFont = Font.CreateDynamicFontFromOSFont("Segoe UI", 14); } catch {} }
        }

        private void BuildDigitalTwinUI()
        {
            GameObject existing = GameObject.Find("DigitalTwin_Canvas");
            if (existing != null) Destroy(existing);

            GameObject canvasObj = new GameObject("DigitalTwin_Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 300;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            scaler.dynamicPixelsPerUnit = 4f;

            canvasObj.AddComponent<GraphicRaycaster>();

            // 1. Navigation Bar (5 tabs: Overview + 4 Turbines)
            BuildFleetNavBar(canvasObj);

            // 2. Top Header Bar
            BuildTopHeader(canvasObj);

            // 3. AI Diagnostics Strip
            BuildTopAIStrip(canvasObj);

            // 4. Left Telemetry Dashboard
            BuildTelemetryPanel(canvasObj);

            // 5. Right Control & Fault Injection Panel
            BuildControlsPanel(canvasObj);

            // 6. AR Maintenance Step-by-Step Overlay
            BuildARMaintenancePanel(canvasObj);

            // 7. Inspection Pop-up
            BuildInspectionPopup(canvasObj);
        }

        private void BuildFleetNavBar(GameObject parent)
        {
            GameObject nav = CreatePanel(parent, "FleetNavBar", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(1280, 36));
            AddPanelBackground(nav, new Color(0.02f, 0.04f, 0.07f, 0.95f));

            float x = -500f;
            tabFleetImg = CreateNavTab(nav, "TabFleet", "🌐 ALL 4 TURBINES", new Vector2(x, 0), new Vector2(190, 30), () =>
            {
                if (fleetManager != null) fleetManager.SelectTurbine(-1);
            });

            x += 215f;
            tabGasImg = CreateNavTab(nav, "TabGas", "✈️ GAS TURBINE (JET)", new Vector2(x, 0), new Vector2(210, 30), () =>
            {
                if (fleetManager != null) fleetManager.SelectTurbine(0);
            });

            x += 225f;
            tabSteamImg = CreateNavTab(nav, "TabSteam", "🏭 STEAM TURBINE", new Vector2(x, 0), new Vector2(200, 30), () =>
            {
                if (fleetManager != null) fleetManager.SelectTurbine(1);
            });

            x += 215f;
            tabHydroImg = CreateNavTab(nav, "TabHydro", "💧 HYDRO TURBINE", new Vector2(x, 0), new Vector2(200, 30), () =>
            {
                if (fleetManager != null) fleetManager.SelectTurbine(2);
            });

            x += 215f;
            tabWindImg = CreateNavTab(nav, "TabWind", "💨 WIND TURBINE", new Vector2(x, 0), new Vector2(200, 30), () =>
            {
                if (fleetManager != null) fleetManager.SelectTurbine(3);
            });
        }

        private Image CreateNavTab(GameObject parent, string name, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent.transform, false);
            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Image img = btnObj.AddComponent<Image>();
            img.color = tabInactiveCol;

            Button btn = btnObj.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.highlightedColor = tabActiveCol;
            cb.pressedColor = tabActiveCol * 0.8f;
            btn.colors = cb;
            btn.onClick.AddListener(onClick);

            CreateText(btnObj, "Text", label, 11, FontStyle.Bold, Vector2.zero, size, TextAnchor.MiddleCenter, Color.white);
            return img;
        }

        private void BuildTopHeader(GameObject parent)
        {
            GameObject header = CreatePanel(parent, "TopHeader", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -60), new Vector2(1300, 46));
            AddPanelBackground(header, new Color(0.03f, 0.05f, 0.09f, 0.95f));

            headerTitleText = CreateText(header, "Title", "REAL-LIFE TURBINE DIGITAL TWIN // MULTI-SYSTEM HEALTH MONITOR", 15, FontStyle.Bold,
                new Vector2(20, 0), new Vector2(750, 32), TextAnchor.MiddleLeft, colCyan);

            // Health Status Badge
            GameObject badge = CreatePanel(header, "HealthBadge", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-15, 0), new Vector2(280, 34));
            healthBadgeBg = badge.AddComponent<Image>();
            healthBadgeBg.color = new Color(0.1f, 0.45f, 0.18f, 0.9f);

            healthBadgeText = CreateText(badge, "BadgeText", "FLEET HEALTH: 98% (OPTIMAL)", 12, FontStyle.Bold,
                Vector2.zero, new Vector2(270, 30), TextAnchor.MiddleCenter, Color.white);
        }

        private void BuildTopAIStrip(GameObject parent)
        {
            GameObject strip = CreatePanel(parent, "AIStrip", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -110), new Vector2(1300, 48));
            AddPanelBackground(strip, new Color(0.05f, 0.08f, 0.14f, 0.92f));

            aiTagText = CreateText(strip, "AITag", "AI DIAGNOSTICS:", 12, FontStyle.Bold, new Vector2(20, 10), new Vector2(140, 22), TextAnchor.MiddleLeft, colCyan);

            aiSummaryText = CreateText(strip, "Summary", "Analyzing multi-turbine sensor stream... All turbine types nominal.", 12, FontStyle.Normal,
                new Vector2(165, 10), new Vector2(830, 22), TextAnchor.MiddleLeft, Color.white);

            aiActionText = CreateText(strip, "Action", "Prescriptive Action: Normal operating parameters across all archetypes.", 11, FontStyle.Italic,
                new Vector2(20, -12), new Vector2(970, 20), TextAnchor.MiddleLeft, colYellow);

            aiRulText = CreateText(strip, "RUL", "FLEET RUL: 18,450 Hrs", 14, FontStyle.Bold,
                new Vector2(1010, 0), new Vector2(270, 36), TextAnchor.MiddleRight, colGreen);
        }

        private void BuildTelemetryPanel(GameObject parent)
        {
            GameObject panel = CreatePanel(parent, "TelemetryPanel", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20, -35), new Vector2(340, 540));
            AddPanelBackground(panel, panelBgCol);

            leftPanelTitle = CreateText(panel, "Title", "REAL-LIFE TELEMETRY STREAM", 14, FontStyle.Bold, new Vector2(0, -15), new Vector2(320, 28), TextAnchor.MiddleCenter, colCyan);

            float y = -48f;
            row1_Val = AddTelemetryRow(panel, "Row1", "Output Power:", "85.4 MW", ref row1_Lbl, ref y, colGreen);
            row2_Val = AddTelemetryRow(panel, "Row2", "Shaft Speed:", "3,000 RPM", ref row2_Lbl, ref y, colCyan);
            row3_Val = AddTelemetryRow(panel, "Row3", "Primary Metric 1:", "0.0", ref row3_Lbl, ref y, Color.white);
            row4_Val = AddTelemetryRow(panel, "Row4", "Primary Metric 2:", "0.0", ref row4_Lbl, ref y, Color.white);
            row5_Val = AddTelemetryRow(panel, "Row5", "Primary Metric 3:", "0.0", ref row5_Lbl, ref y, Color.white);
            row6_Val = AddTelemetryRow(panel, "Row6", "Bearing #1 Temp:", "68.0 °C", ref row6_Lbl, ref y, Color.white);
            row7_Val = AddTelemetryRow(panel, "Row7", "Bearing #2 Temp:", "72.5 °C", ref row7_Lbl, ref y, Color.white);
            row8_Val = AddTelemetryRow(panel, "Row8", "Vibration RMS:", "1.85 mm/s (Zone A)", ref row8_Lbl, ref y, colGreen);
            row9_Val = AddTelemetryRow(panel, "Row9", "Shaft Runout:", "16.5 µm", ref row9_Lbl, ref y, Color.white);
            row10_Val = AddTelemetryRow(panel, "Row10", "Lube Oil P:", "3.20 Bar", ref row10_Lbl, ref y, Color.white);

            isoNoteText = CreateText(panel, "IsoNote", "Real-Life Turbine Archetypes\nGas -> Steam -> Hydro -> Wind", 11, FontStyle.Italic,
                new Vector2(0, -495), new Vector2(310, 36), TextAnchor.MiddleCenter, new Color(0.65f, 0.75f, 0.85f));
        }

        private Text AddTelemetryRow(GameObject panel, string name, string label, string defaultVal, ref Text lblRef, ref float yPos, Color valCol)
        {
            lblRef = CreateText(panel, name + "_Lbl", label, 12, FontStyle.Normal, new Vector2(18, yPos), new Vector2(170, 22), TextAnchor.MiddleLeft, new Color(0.75f, 0.85f, 0.95f));
            Text val = CreateText(panel, name + "_Val", defaultVal, 12, FontStyle.Bold, new Vector2(165, yPos), new Vector2(155, 22), TextAnchor.MiddleRight, valCol);
            yPos -= 36f;
            return val;
        }

        private void BuildControlsPanel(GameObject parent)
        {
            GameObject panel = CreatePanel(parent, "ControlsPanel", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-20, -35), new Vector2(320, 820));
            AddPanelBackground(panel, panelBgCol);

            rightPanelTitle = CreateText(panel, "Title", "AI FAULT INJECTION & MODES", 14, FontStyle.Bold, new Vector2(0, -15), new Vector2(300, 28), TextAnchor.MiddleCenter, colCyan);

            float y = -50f;
            btnNominal = CreateButton(panel, "BtnNominal", "🟢 All Units Healthy", new Vector2(0, y), new Vector2(280, 38), new Color(0.12f, 0.38f, 0.2f), () =>
            {
                if (fleetManager != null && fleetManager.selectedIndex == -1)
                {
                    foreach (var fi in fleetManager.faultInjectors) if (fi != null) fi.ClearFaults();
                }
                else if (faultInjector != null)
                {
                    faultInjector.ClearFaults();
                }
            });
            btnNominalText = btnNominal.GetComponentInChildren<Text>();

            y -= 46f;
            btnFault1 = CreateButton(panel, "BtnFault1", "⚠️ Inject Thermal/Bearing Fault", new Vector2(0, y), new Vector2(280, 38), new Color(0.48f, 0.22f, 0.08f), () =>
            {
                if (faultInjector != null) faultInjector.InjectBearing2Failure();
            });
            btnFault1Text = btnFault1.GetComponentInChildren<Text>();

            y -= 46f;
            btnFault2 = CreateButton(panel, "BtnFault2", "⚠️ Inject Imbalance / Cavitation", new Vector2(0, y), new Vector2(280, 38), new Color(0.48f, 0.22f, 0.08f), () =>
            {
                if (faultInjector != null) faultInjector.InjectBladeImbalance();
            });
            btnFault2Text = btnFault2.GetComponentInChildren<Text>();

            y -= 46f;
            btnFault3 = CreateButton(panel, "BtnFault3", "⚠️ Inject Seal / Valve Leak", new Vector2(0, y), new Vector2(280, 38), new Color(0.42f, 0.18f, 0.18f), () =>
            {
                if (faultInjector != null) faultInjector.InjectSealLeakage();
            });
            btnFault3Text = btnFault3.GetComponentInChildren<Text>();

            y -= 52f;
            CreateText(panel, "ARModeLbl", "AR ASSISTED MAINTENANCE", 13, FontStyle.Bold, new Vector2(0, y), new Vector2(280, 22), TextAnchor.MiddleCenter, colCyan);

            y -= 38f;
            btnToggleAR = CreateButton(panel, "BtnToggleAR", "🛠️ Toggle AR Maintenance SOP", new Vector2(0, y), new Vector2(280, 40), new Color(0.15f, 0.35f, 0.65f), () =>
            {
                if (maintenanceAssistant != null)
                {
                    maintenanceAssistant.isMaintenanceModeActive = !maintenanceAssistant.isMaintenanceModeActive;
                    if (arMaintenancePanel != null)
                    {
                        arMaintenancePanel.SetActive(maintenanceAssistant.isMaintenanceModeActive);
                    }
                }
            });

            // Turbine Speed Control Section
            y -= 50f;
            CreateText(panel, "ThrottleLbl", "TURBINE SPEED & LOAD", 13, FontStyle.Bold, new Vector2(0, y), new Vector2(280, 22), TextAnchor.MiddleCenter, Color.white);

            y -= 38f;
            CreateButton(panel, "BtnSpeedUp", "🔼 SPEED UP (+15%)", new Vector2(0, y), new Vector2(280, 36), new Color(0.12f, 0.5f, 0.65f), () =>
            {
                AdjustThrottle(0.15f);
            });

            y -= 40f;
            CreateButton(panel, "BtnSpeedDown", "🔽 SPEED DOWN (-15%)", new Vector2(0, y), new Vector2(280, 36), new Color(0.15f, 0.3f, 0.45f), () =>
            {
                AdjustThrottle(-0.15f);
            });

            // Quick Preset Buttons: 25%, 50%, 100%
            y -= 38f;
            CreateButton(panel, "BtnSpeed25", "25%", new Vector2(-95, y), new Vector2(80, 30), new Color(0.15f, 0.25f, 0.35f), () =>
            {
                SetThrottle(0.25f);
            });
            CreateButton(panel, "BtnSpeed50", "50%", new Vector2(0, y), new Vector2(80, 30), new Color(0.15f, 0.35f, 0.45f), () =>
            {
                SetThrottle(0.50f);
            });
            CreateButton(panel, "BtnSpeed100", "100%", new Vector2(95, y), new Vector2(80, 30), new Color(0.15f, 0.45f, 0.35f), () =>
            {
                SetThrottle(1.0f);
            });

            y -= 34f;
            throttleValText = CreateText(panel, "ThrottleVal", "LOAD: 75%", 11, FontStyle.Bold, new Vector2(0, y), new Vector2(280, 20), TextAnchor.MiddleCenter, colCyan);

            y -= 30f;
            CreateText(panel, "AdvancedLbl", "ADVANCED FEATURES", 13, FontStyle.Bold, new Vector2(0, y), new Vector2(280, 22), TextAnchor.MiddleCenter, colCyan);

            y -= 36f;
            CreateButton(panel, "BtnCutaway", "🔬 X-RAY CUTAWAY", new Vector2(0, y), new Vector2(280, 34), new Color(0.35f, 0.18f, 0.55f), () =>
            {
                if (fleetManager != null && fleetManager.cutawayController != null)
                    fleetManager.cutawayController.ToggleCutaway();
            });

            y -= 38f;
            CreateButton(panel, "BtnThermal", "🌡️ THERMAL FLIR", new Vector2(0, y), new Vector2(280, 34), new Color(0.55f, 0.25f, 0.08f), () =>
            {
                if (fleetManager != null && fleetManager.thermalVision != null)
                    fleetManager.thermalVision.ToggleThermalMode();
            });

            y -= 38f;
            CreateButton(panel, "BtnFlow", "💨 SHOW/HIDE FLOW", new Vector2(0, y), new Vector2(280, 34), new Color(0.1f, 0.4f, 0.55f), () =>
            {
                if (fleetManager != null && fleetManager.flowAnimator != null)
                    fleetManager.flowAnimator.ToggleFlow();
            });

            y -= 38f;
            CreateButton(panel, "BtnMute", "🔇 MUTE / UNMUTE AUDIO", new Vector2(0, y), new Vector2(280, 34), new Color(0.3f, 0.3f, 0.35f), () =>
            {
                if (fleetManager != null && fleetManager.audioEngine != null)
                    fleetManager.audioEngine.ToggleMute();
            });

            y -= 30f;
            CreateText(panel, "HotspotTip", "Tip: Click tabs above to switch turbines.", 11, FontStyle.Italic,
                new Vector2(0, y), new Vector2(280, 24), TextAnchor.MiddleCenter, new Color(0.6f, 0.85f, 0.95f));
        }

        private void AdjustThrottle(float delta)
        {
            if (fleetManager != null)
            {
                if (fleetManager.selectedIndex == -1)
                {
                    foreach (var tel in fleetManager.telemetries)
                    {
                        if (tel != null) tel.loadFactor = Mathf.Clamp01(tel.loadFactor + delta);
                    }
                    foreach (var u in fleetManager.turbineUnits)
                    {
                        if (u != null)
                        {
                            var ec = u.GetComponent<EngineController>();
                            if (ec != null) ec.SetThrottle(Mathf.Clamp01(ec.throttle + delta));
                        }
                    }
                }
                else
                {
                    var tel = fleetManager.GetActiveTelemetry();
                    if (tel != null) tel.loadFactor = Mathf.Clamp01(tel.loadFactor + delta);
                    var ec = fleetManager.GetActiveEngineController();
                    if (ec != null) ec.SetThrottle(Mathf.Clamp01(ec.throttle + delta));
                }
            }
            else
            {
                if (telemetry != null) telemetry.loadFactor = Mathf.Clamp01(telemetry.loadFactor + delta);
                if (engineController != null) engineController.SetThrottle(Mathf.Clamp01(engineController.throttle + delta));
            }
        }

        private void SetThrottle(float val)
        {
            if (fleetManager != null)
            {
                if (fleetManager.selectedIndex == -1)
                {
                    foreach (var tel in fleetManager.telemetries)
                    {
                        if (tel != null) tel.loadFactor = val;
                    }
                    foreach (var u in fleetManager.turbineUnits)
                    {
                        if (u != null)
                        {
                            var ec = u.GetComponent<EngineController>();
                            if (ec != null) ec.SetThrottle(val);
                        }
                    }
                }
                else
                {
                    var tel = fleetManager.GetActiveTelemetry();
                    if (tel != null) tel.loadFactor = val;
                    var ec = fleetManager.GetActiveEngineController();
                    if (ec != null) ec.SetThrottle(val);
                }
            }
            else
            {
                if (telemetry != null) telemetry.loadFactor = val;
                if (engineController != null) engineController.SetThrottle(val);
            }
        }

        public void OnTurbineSelectionChanged(int index)
        {
            UpdateActiveReferences();

            // Update Tab highlights
            if (tabFleetImg != null) tabFleetImg.color = (index == -1) ? tabActiveCol : tabInactiveCol;
            if (tabGasImg != null) tabGasImg.color = (index == 0) ? tabActiveCol : tabInactiveCol;
            if (tabSteamImg != null) tabSteamImg.color = (index == 1) ? tabActiveCol : tabInactiveCol;
            if (tabHydroImg != null) tabHydroImg.color = (index == 2) ? tabActiveCol : tabInactiveCol;
            if (tabWindImg != null) tabWindImg.color = (index == 3) ? tabActiveCol : tabInactiveCol;

            if (index == -1)
            {
                if (headerTitleText != null) headerTitleText.text = "REAL-LIFE TURBINES // MULTI-SYSTEM FLEET OVERVIEW";
                if (leftPanelTitle != null) leftPanelTitle.text = "FLEET POWER & STATUS";
                if (rightPanelTitle != null) rightPanelTitle.text = "FLEET SCENARIOS & CONTROL";
                if (btnNominalText != null) btnNominalText.text = "🟢 All Turbines Healthy";
                if (btnFault1Text != null) btnFault1Text.text = "⚠️ Inject Steam Bearing Spall";
                if (btnFault2Text != null) btnFault2Text.text = "⚠️ Inject Hydro Cavitation";
                if (btnFault3Text != null) btnFault3Text.text = "⚠️ Inject Wind Gearbox Pitting";
                if (isoNoteText != null) isoNoteText.text = "Comparing 4 Real-Life Turbines\nGas | Steam | Hydro | Wind";
            }
            else
            {
                string uName = (telemetry != null) ? telemetry.turbineName.ToUpper() : $"TURBINE {index + 1}";
                if (headerTitleText != null) headerTitleText.text = $"{uName} // AI DIGITAL TWIN";
                if (leftPanelTitle != null) leftPanelTitle.text = $"{uName} TELEMETRY";
                if (rightPanelTitle != null) rightPanelTitle.text = $"{uName} FAULT TESTING";
                if (btnNominalText != null) btnNominalText.text = "🟢 Unit Baseline Healthy";

                switch (index)
                {
                    case 0: // Gas
                        if (btnFault1Text != null) btnFault1Text.text = "⚠️ Inject Combustor TIT Overheat";
                        if (btnFault2Text != null) btnFault2Text.text = "⚠️ Inject Compressor Surge";
                        if (btnFault3Text != null) btnFault3Text.text = "⚠️ Inject Fuel Nozzle Coking";
                        if (isoNoteText != null) isoNoteText.text = "Aero-Derivative Brayton Cycle\nTIT Limit: 1400°C | CPR: 32:1";
                        break;
                    case 1: // Steam
                        if (btnFault1Text != null) btnFault1Text.text = "⚠️ Inject Tilting-Pad Spall";
                        if (btnFault2Text != null) btnFault2Text.text = "⚠️ Inject Blade Dynamic Creep";
                        if (btnFault3Text != null) btnFault3Text.text = "⚠️ Inject Labyrinth Seal Bypass";
                        if (isoNoteText != null) isoNoteText.text = "Supercritical Rankine Cycle\nInlet: 168 Bar / 550°C | Condenser Vacuum";
                        break;
                    case 2: // Hydro
                        if (btnFault1Text != null) btnFault1Text.text = "⚠️ Inject Runner Cavitation";
                        if (btnFault2Text != null) btnFault2Text.text = "⚠️ Inject Wicket Gate Jam";
                        if (btnFault3Text != null) btnFault3Text.text = "⚠️ Inject Draft Tube Surge";
                        if (isoNoteText != null) isoNoteText.text = "Hydraulic Francis Reaction Runner\nHead: 152m | Flow: 82 m³/s";
                        break;
                    case 3: // Wind
                        if (btnFault1Text != null) btnFault1Text.text = "⚠️ Inject Planetary Gearbox Pitting";
                        if (btnFault2Text != null) btnFault2Text.text = "⚠️ Inject Blade Delamination";
                        if (btnFault3Text != null) btnFault3Text.text = "⚠️ Inject Pitch Drive Slip";
                        if (isoNoteText != null) isoNoteText.text = "Aerodynamic Lift HAWT (5.0 MW)\n1:110 Gearbox | Pitch Control";
                        break;
                }
            }

            if (maintenanceAssistant != null && arMaintenancePanel != null && arMaintenancePanel.activeSelf)
            {
                RefreshARStepUI();
            }
        }

        private void BuildARMaintenancePanel(GameObject parent)
        {
            arMaintenancePanel = CreatePanel(parent, "ARMaintenancePanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(700, 270));
            AddPanelBackground(arMaintenancePanel, new Color(0.02f, 0.05f, 0.1f, 0.96f));

            arProgressText = CreateText(arMaintenancePanel, "StepCount", "STEP 1 OF 6", 12, FontStyle.Bold,
                new Vector2(20, 110), new Vector2(300, 24), TextAnchor.MiddleLeft, colCyan);

            arStepTitleText = CreateText(arMaintenancePanel, "Title", "Lockout / Tagout (LOTO)", 15, FontStyle.Bold,
                new Vector2(20, 85), new Vector2(660, 28), TextAnchor.MiddleLeft, colGreen);

            arInstructionText = CreateText(arMaintenancePanel, "Instruction", "Isolate energy source...", 13, FontStyle.Normal,
                new Vector2(20, 30), new Vector2(660, 60), TextAnchor.UpperLeft, Color.white);

            arSafetyText = CreateText(arMaintenancePanel, "Safety", "CRITICAL: Live energy hazard.", 12, FontStyle.Italic,
                new Vector2(20, -32), new Vector2(660, 32), TextAnchor.UpperLeft, colOrange);

            arToolsText = CreateText(arMaintenancePanel, "Tools", "Tools: LOTO kit, Calibrated sensors.", 11, FontStyle.Normal,
                new Vector2(20, -70), new Vector2(660, 24), TextAnchor.UpperLeft, new Color(0.7f, 0.85f, 0.95f));

            CreateButton(arMaintenancePanel, "BtnPrev", "◀ Prev Step", new Vector2(-120, -105), new Vector2(150, 36), new Color(0.2f, 0.3f, 0.45f), () =>
            {
                if (maintenanceAssistant != null)
                {
                    maintenanceAssistant.PreviousStep();
                    RefreshARStepUI();
                }
            });

            CreateButton(arMaintenancePanel, "BtnNext", "Next Step ▶", new Vector2(120, -105), new Vector2(150, 36), new Color(0.15f, 0.45f, 0.3f), () =>
            {
                if (maintenanceAssistant != null)
                {
                    maintenanceAssistant.NextStep();
                    RefreshARStepUI();
                }
            });

            arMaintenancePanel.SetActive(false);
        }

        private void BuildInspectionPopup(GameObject parent)
        {
            inspectionPopup = CreatePanel(parent, "InspectionPopup", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(680, 480));
            AddPanelBackground(inspectionPopup, new Color(0.03f, 0.06f, 0.11f, 0.98f));

            inspectionText = CreateText(inspectionPopup, "InspectDetails", "Component details...", 12, FontStyle.Normal,
                new Vector2(25, 20), new Vector2(630, 390), TextAnchor.UpperLeft, Color.white);

            CreateButton(inspectionPopup, "BtnClose", "✖ CLOSE INSPECTION", new Vector2(0, -205), new Vector2(200, 38), new Color(0.35f, 0.15f, 0.15f), () =>
            {
                if (inspectionPopup != null) inspectionPopup.SetActive(false);
            });

            inspectionPopup.SetActive(false);
        }

        public void ShowComponentInspectionPopup(string content)
        {
            if (inspectionPopup != null && inspectionText != null)
            {
                inspectionText.text = content;
                inspectionPopup.SetActive(true);
            }
        }

        private void Update()
        {
            UpdateLiveTelemetry();
            UpdateAIStatus();
        }

        private void UpdateLiveTelemetry()
        {
            bool isFleet = (fleetManager != null && fleetManager.selectedIndex == -1);

            if (isFleet && fleetManager != null)
            {
                if (row1_Lbl != null) row1_Lbl.text = "Total Fleet Power:";
                if (row1_Val != null) { row1_Val.text = $"{fleetManager.totalFleetPowerMW:F1} MW"; row1_Val.color = colGreen; }

                if (row2_Lbl != null) row2_Lbl.text = "Total Capacity:";
                if (row2_Val != null) { row2_Val.text = "440.0 MW"; row2_Val.color = Color.white; }

                if (row3_Lbl != null) row3_Lbl.text = "Active Units:";
                if (row3_Val != null) { row3_Val.text = $"{fleetManager.turbineUnits.Count} / 4 Online"; row3_Val.color = colCyan; }

                if (fleetManager.telemetries.Count >= 4)
                {
                    if (row4_Lbl != null) row4_Lbl.text = "✈️ Gas Turbine:";
                    if (row4_Val != null) { row4_Val.text = $"{fleetManager.telemetries[0].powerOutputMW:F1} MW ({fleetManager.telemetries[0].netThrustKN:F0} kN)"; }

                    if (row5_Lbl != null) row5_Lbl.text = "🏭 Steam Turbine:";
                    if (row5_Val != null) { row5_Val.text = $"{fleetManager.telemetries[1].powerOutputMW:F1} MW ({fleetManager.telemetries[1].steamInletPressureBar:F0} Bar)"; }

                    if (row6_Lbl != null) row6_Lbl.text = "💧 Hydro Turbine:";
                    if (row6_Val != null) { row6_Val.text = $"{fleetManager.telemetries[2].powerOutputMW:F1} MW ({fleetManager.telemetries[2].hydraulicHeadMeters:F0} m Head)"; }

                    if (row7_Lbl != null) row7_Lbl.text = "💨 Wind Turbine:";
                    if (row7_Val != null) { row7_Val.text = $"{fleetManager.telemetries[3].powerOutputMW:F2} MW ({fleetManager.telemetries[3].ambientWindSpeedMs:F1} m/s)"; }
                }

                if (row8_Lbl != null) row8_Lbl.text = "Vibration Peak:";
                if (row8_Val != null) { row8_Val.text = "1.85 mm/s (Zone A)"; row8_Val.color = colGreen; }

                if (row9_Lbl != null) row9_Lbl.text = "Active Alerts:";
                if (row9_Val != null)
                {
                    row9_Val.text = (fleetManager.activeAlertsCount > 0) ? $"{fleetManager.activeAlertsCount} ALERT(S)" : "0 (ALL NOMINAL)";
                    row9_Val.color = (fleetManager.activeAlertsCount > 0) ? colRed : colGreen;
                }

                if (row10_Lbl != null) row10_Lbl.text = "Fleet Health:";
                if (row10_Val != null)
                {
                    row10_Val.text = $"{fleetManager.averageFleetHealth:F1}%";
                    row10_Val.color = (fleetManager.averageFleetHealth < 75f) ? colRed : colGreen;
                }
            }
            else if (telemetry != null)
            {
                if (row1_Lbl != null) row1_Lbl.text = "Power Output:";
                if (row1_Val != null) { row1_Val.text = $"{telemetry.powerOutputMW:F1} MW"; row1_Val.color = colGreen; }

                if (row2_Lbl != null) row2_Lbl.text = "Rotor / Gen Speed:";
                if (row2_Val != null) { row2_Val.text = $"{telemetry.shaftSpeedRPM:F0} RPM"; row2_Val.color = colCyan; }

                // Customize rows 3, 4, 5 based on real-life turbine archetype
                switch (telemetry.turbineType)
                {
                    case RealTurbineType.GasTurbine_JetAero:
                        if (row3_Lbl != null) row3_Lbl.text = "Net Thrust:";
                        if (row3_Val != null) { row3_Val.text = $"{telemetry.netThrustKN:F1} kN"; row3_Val.color = colCyan; }
                        if (row4_Lbl != null) row4_Lbl.text = "Entry Temp (TIT):";
                        if (row4_Val != null) { row4_Val.text = $"{telemetry.turbineEntryTempTIT:F0} °C"; row4_Val.color = (telemetry.turbineEntryTempTIT > 1400f) ? colRed : Color.white; }
                        if (row5_Lbl != null) row5_Lbl.text = "Pressure Ratio:";
                        if (row5_Val != null) { row5_Val.text = $"{telemetry.compressorPressureRatio:F1}:1 (CDP)"; row5_Val.color = Color.white; }
                        break;

                    case RealTurbineType.SteamTurbine_PowerPlant:
                        if (row3_Lbl != null) row3_Lbl.text = "Steam Inlet P:";
                        if (row3_Val != null) { row3_Val.text = $"{telemetry.steamInletPressureBar:F1} Bar"; row3_Val.color = colCyan; }
                        if (row4_Lbl != null) row4_Lbl.text = "Steam Inlet Temp:";
                        if (row4_Val != null) { row4_Val.text = $"{telemetry.steamInletTempC:F1} °C"; row4_Val.color = Color.white; }
                        if (row5_Lbl != null) row5_Lbl.text = "Condenser Vacuum:";
                        if (row5_Val != null) { row5_Val.text = $"{telemetry.condenserVacuumMbar:F1} mbar"; row5_Val.color = Color.white; }
                        break;

                    case RealTurbineType.HydroTurbine_Francis:
                        if (row3_Lbl != null) row3_Lbl.text = "Net Water Head:";
                        if (row3_Val != null) { row3_Val.text = $"{telemetry.hydraulicHeadMeters:F1} m"; row3_Val.color = colCyan; }
                        if (row4_Lbl != null) row4_Lbl.text = "Water Flow Rate:";
                        if (row4_Val != null) { row4_Val.text = $"{telemetry.waterFlowRateM3s:F1} m³/s"; row4_Val.color = Color.white; }
                        if (row5_Lbl != null) row5_Lbl.text = "Wicket Gate Open:";
                        if (row5_Val != null) { row5_Val.text = $"{telemetry.wicketGateOpeningPct:F0}%"; row5_Val.color = Color.white; }
                        break;

                    case RealTurbineType.WindTurbine_HAWT:
                        if (row3_Lbl != null) row3_Lbl.text = "Wind Velocity:";
                        if (row3_Val != null) { row3_Val.text = $"{telemetry.ambientWindSpeedMs:F1} m/s"; row3_Val.color = colCyan; }
                        if (row4_Lbl != null) row4_Lbl.text = "Blade Pitch Angle:";
                        if (row4_Val != null) { row4_Val.text = $"{telemetry.bladePitchAngleDeg:F1}°"; row4_Val.color = Color.white; }
                        if (row5_Lbl != null) row5_Lbl.text = "Tip Speed Ratio:";
                        if (row5_Val != null) { row5_Val.text = $"{telemetry.tipSpeedRatio:F2} (λ)"; row5_Val.color = Color.white; }
                        break;
                }

                if (row6_Lbl != null) row6_Lbl.text = "Bearing #1 Temp:";
                if (row6_Val != null) { row6_Val.text = $"{telemetry.bearing1TempC:F1} °C"; row6_Val.color = Color.white; }

                if (row7_Lbl != null) row7_Lbl.text = "Bearing #2 Temp:";
                if (row7_Val != null)
                {
                    row7_Val.text = $"{telemetry.bearing2TempC:F1} °C";
                    row7_Val.color = (telemetry.bearing2TempC > 88f) ? colRed : (telemetry.bearing2TempC > 80f) ? colYellow : Color.white;
                }

                if (row8_Lbl != null) row8_Lbl.text = "Vibration RMS:";
                if (row8_Val != null)
                {
                    string zone = (telemetry.vibrationRMS < 2.8f) ? "Zone A" : (telemetry.vibrationRMS < 4.5f) ? "Zone B" : (telemetry.vibrationRMS < 7.1f) ? "Zone C" : "Zone D (TRIP)";
                    row8_Val.text = $"{telemetry.vibrationRMS:F2} mm/s ({zone})";
                    row8_Val.color = (telemetry.vibrationRMS > 5.5f) ? colRed : (telemetry.vibrationRMS > 3.5f) ? colYellow : colGreen;
                }

                if (row9_Lbl != null) row9_Lbl.text = "Shaft Eccentricity:";
                if (row9_Val != null)
                {
                    row9_Val.text = $"{telemetry.shaftEccentricityMicrons:F1} µm";
                    row9_Val.color = (telemetry.shaftEccentricityMicrons > 30f) ? colOrange : Color.white;
                }

                if (row10_Lbl != null) row10_Lbl.text = "Lube Pressure:";
                if (row10_Val != null) { row10_Val.text = $"{telemetry.lubeOilPressureBar:F2} Bar"; row10_Val.color = Color.white; }
            }

            if (throttleValText != null)
            {
                float load = (telemetry != null) ? telemetry.loadFactor : (engineController != null ? engineController.throttle : 0.75f);
                throttleValText.text = $"LOAD / SPEED: {(load * 100f):F0}%";
            }
        }

        private void UpdateAIStatus()
        {
            bool isFleet = (fleetManager != null && fleetManager.selectedIndex == -1);

            if (isFleet && fleetManager != null)
            {
                if (healthBadgeText != null && healthBadgeBg != null)
                {
                    healthBadgeText.text = $"FLEET HEALTH: {fleetManager.averageFleetHealth:F1}% (ONLINE)";
                    healthBadgeBg.color = (fleetManager.activeAlertsCount > 0) ? new Color(0.6f, 0.12f, 0.12f, 0.95f) : new Color(0.1f, 0.45f, 0.18f, 0.9f);
                }

                if (aiSummaryText != null)
                {
                    aiSummaryText.text = (fleetManager.activeAlertsCount > 0)
                        ? $"FLEET ALERT: Detected anomaly on {fleetManager.activeAlertsCount} turbine system(s). Review unit diagnostics."
                        : "Fleet operation nominal. All 4 turbine types (Gas, Steam, Hydro, Wind) operating within design envelopes.";
                }

                if (aiActionText != null)
                {
                    aiActionText.text = (fleetManager.activeAlertsCount > 0)
                        ? "Action: Select affected turbine above to view root cause, failure mode, and launch AR Maintenance."
                        : "Recommended Action: Maintain active dispatch. Combined output: 440 MW nominal.";
                }

                if (aiRulText != null)
                {
                    aiRulText.text = "FLEET RUL: 18,450 Hrs";
                    aiRulText.color = colGreen;
                }
            }
            else if (aiEngine != null)
            {
                if (healthBadgeText != null && healthBadgeBg != null)
                {
                    string statusLabel = aiEngine.healthStatus.ToString().ToUpper();
                    healthBadgeText.text = $"HEALTH: {aiEngine.overallHealthIndex:F1}% ({statusLabel})";

                    switch (aiEngine.healthStatus)
                    {
                        case HealthStatus.Optimal:
                        case HealthStatus.Good:
                            healthBadgeBg.color = new Color(0.1f, 0.45f, 0.18f, 0.9f);
                            break;
                        case HealthStatus.Advisory:
                            healthBadgeBg.color = new Color(0.55f, 0.42f, 0.05f, 0.9f);
                            break;
                        case HealthStatus.CriticalAlert:
                        case HealthStatus.EmergencyTrip:
                            healthBadgeBg.color = new Color(0.6f, 0.12f, 0.12f, 0.95f);
                            break;
                    }
                }

                if (aiSummaryText != null) aiSummaryText.text = aiEngine.latestDiagnosticSummary;
                if (aiActionText != null) aiActionText.text = aiEngine.prescriptiveRecommendation;
                if (aiRulText != null)
                {
                    aiRulText.text = $"RUL: {aiEngine.remainingUsefulLifeHours:N0} Hrs";
                    aiRulText.color = (aiEngine.remainingUsefulLifeHours < 5000f) ? colRed : colGreen;
                }
            }

            if (maintenanceAssistant != null && maintenanceAssistant.isMaintenanceModeActive)
            {
                RefreshARStepUI();
            }
        }

        private void RefreshARStepUI()
        {
            if (maintenanceAssistant == null) return;

            MaintenanceStep step = maintenanceAssistant.GetCurrentStep();
            if (step != null)
            {
                if (arProgressText != null)
                    arProgressText.text = $"STEP {maintenanceAssistant.currentStepIndex + 1} OF {maintenanceAssistant.procedureSteps.Count}  |  TARGET: {step.targetSubsystem}";
                if (arStepTitleText != null)
                    arStepTitleText.text = step.stepTitle;
                if (arInstructionText != null)
                    arInstructionText.text = step.instructionText;
                if (arSafetyText != null)
                    arSafetyText.text = "⚠️ " + step.safetyNotice;
                if (arToolsText != null)
                    arToolsText.text = "🔧 Tools: " + step.requiredTools;
            }
        }

        // ================= UI HELPER UTILITIES =================
        private GameObject CreatePanel(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent.transform, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            return obj;
        }

        private void AddPanelBackground(GameObject obj, Color color)
        {
            Image img = obj.AddComponent<Image>();
            img.color = color;
        }

        private Text CreateText(GameObject parent, string name, string content, int fontSize, FontStyle style, Vector2 pos, Vector2 size, TextAnchor alignment, Color color)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent.transform, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Text txt = obj.AddComponent<Text>();
            txt.text = content;
            txt.font = uiFont;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.alignment = alignment;
            txt.color = color;
            txt.raycastTarget = false;
            return txt;
        }

        private GameObject CreateButton(GameObject parent, string name, string label, Vector2 pos, Vector2 size, Color btnColor, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent.transform, false);
            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Image img = btnObj.AddComponent<Image>();
            img.color = btnColor;

            Button btn = btnObj.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.highlightedColor = btnColor * 1.25f;
            cb.pressedColor = btnColor * 0.8f;
            btn.colors = cb;
            btn.onClick.AddListener(onClick);

            CreateText(btnObj, "Text", label, 12, FontStyle.Bold, Vector2.zero, size, TextAnchor.MiddleCenter, Color.white);
            return btnObj;
        }
    }
}

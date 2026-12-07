using System;
using UnityEngine;

namespace DigitalTwin
{
    public enum HealthStatus
    {
        Optimal,        // Health 90-100% (Green)
        Good,           // Health 75-89%  (Cyan/Green)
        Advisory,       // Health 55-74%  (Yellow)
        CriticalAlert,  // Health 30-54%  (Orange)
        EmergencyTrip   // Health < 30%   (Red)
    }

    /// <summary>
    /// AI Predictive Maintenance & Anomaly Detection Engine for Real-Life Turbines:
    /// - Gas Turbine (Jet / Industrial)
    /// - Steam Turbine (Supercritical Power Plant)
    /// - Hydroelectric Turbine (Francis Runner)
    /// - Wind Turbine (Utility HAWT)
    /// Analyzes multivariate physical streams, classifies domain-specific failure modes,
    /// computes Remaining Useful Life (RUL), and outputs prescriptive maintenance actions.
    /// </summary>
    public class TurbineAIEngine : MonoBehaviour
    {
        [Header("=== AI Diagnostics Output ===")]
        public HealthStatus healthStatus = HealthStatus.Optimal;
        [Range(0f, 100f)] public float overallHealthIndex = 98.4f;
        [Range(0f, 100f)] public float anomalyScore = 1.6f;
        public float remainingUsefulLifeHours = 18450f;
        public string diagnosedFailureMode = "None (Nominal)";
        [Range(0f, 100f)] public float aiModelConfidence = 96.8f;

        [Header("=== Diagnostic Feed ===")]
        [TextArea(2, 4)]
        public string latestDiagnosticSummary = "All mechanical & thermodynamic parameters nominal.";
        [TextArea(2, 3)]
        public string prescriptiveRecommendation = "Continue scheduled baseline operation.";

        public event Action<HealthStatus, string, string> OnHealthAlertChanged;

        private TurbineTelemetry telemetry;
        private float diagnosticEvaluationTimer = 0f;

        private void Awake()
        {
            telemetry = GetComponent<TurbineTelemetry>();
            if (telemetry == null) telemetry = GetComponentInParent<TurbineTelemetry>();
        }

        private void Update()
        {
            if (telemetry == null) return;

            diagnosticEvaluationTimer += Time.deltaTime;
            if (diagnosticEvaluationTimer >= 0.15f)
            {
                diagnosticEvaluationTimer = 0f;
                RunAIInference();
            }
        }

        public void RunAIInference()
        {
            float vib = telemetry.vibrationRMS;
            float b2 = telemetry.bearing2TempC;
            float rawAnomaly = 0f;

            // Universal vibration & temperature anomaly factors
            float vibAnomaly = Mathf.InverseLerp(2.8f, 7.0f, vib) * 45f;
            float tempAnomaly = Mathf.InverseLerp(78f, 105f, b2) * 40f;
            rawAnomaly = Mathf.Clamp(vibAnomaly + tempAnomaly, 0f, 100f);

            // Turbine-specific pattern anomaly detection
            switch (telemetry.turbineType)
            {
                case RealTurbineType.GasTurbine_JetAero:
                    if (telemetry.turbineEntryTempTIT > 1395f || b2 > 88f)
                    {
                        rawAnomaly = Mathf.Max(rawAnomaly, 78f);
                        diagnosedFailureMode = "HPT Thermal Blade Creep & Combustor Overheat";
                        latestDiagnosticSummary = $"CRITICAL: Gas Turbine Entry Temp (TIT: {telemetry.turbineEntryTempTIT:F0}°C) exceeds thermal limit. Core vibration: {vib:F2} mm/s.";
                        prescriptiveRecommendation = "AR ACTION: Launch AR Maintenance -> Borescope Stage 1 High-Pressure Turbine (HPT) nozzle guide vanes.";
                    }
                    else if (telemetry.faultPressureDropOffset > 5f)
                    {
                        rawAnomaly = Mathf.Max(rawAnomaly, 55f);
                        diagnosedFailureMode = "Compressor Stall / Surge Boundary Margin Decay";
                        latestDiagnosticSummary = $"WARNING: Compressor Pressure Ratio drop detected ({telemetry.compressorPressureRatio:F1}:1).";
                        prescriptiveRecommendation = "AR ACTION: Inspect variable stator vanes (VSV) and bleed valve actuators.";
                    }
                    else
                    {
                        diagnosedFailureMode = "None (Nominal)";
                        latestDiagnosticSummary = "Gas turbine aerothermal cycle optimal. N1/N2 spool frequencies balanced.";
                        prescriptiveRecommendation = "Operating within design heat rate. Next routine inspection in 2,400 hours.";
                    }
                    break;

                case RealTurbineType.SteamTurbine_PowerPlant:
                    if (b2 > 88f && vib > 4.5f)
                    {
                        rawAnomaly = Mathf.Max(rawAnomaly, 82f);
                        diagnosedFailureMode = "Hydrodynamic Tilting-Pad Bearing Spallation";
                        latestDiagnosticSummary = $"CRITICAL: Bearing #2 outer race spalling detected! Temp: {b2:F1}°C (Max 80°C), Vib: {vib:F2} mm/s.";
                        prescriptiveRecommendation = "AR ACTION: Launch AR Maintenance -> Unbolt bearing pedestal and inspect babbitt pad wear.";
                    }
                    else if (telemetry.faultPressureDropOffset > 10f)
                    {
                        rawAnomaly = Mathf.Max(rawAnomaly, 60f);
                        diagnosedFailureMode = "Labyrinth Steam Seal Degradation & Bypass";
                        latestDiagnosticSummary = $"ADVISORY: Steam differential loss: {telemetry.faultPressureDropOffset:F1} Bar. Shaft expansion: {telemetry.shaftDiffExpansionMm:F2} mm.";
                        prescriptiveRecommendation = "AR ACTION: Schedule packing gland segment overhaul during next plant turnaround.";
                    }
                    else
                    {
                        diagnosedFailureMode = "None (Nominal)";
                        latestDiagnosticSummary = "Supercritical steam expansion nominal. Condenser vacuum 48 mbar maintained.";
                        prescriptiveRecommendation = "Baseload dispatch optimal. Next predictive borescope in 3,200 hours.";
                    }
                    break;

                case RealTurbineType.HydroTurbine_Francis:
                    if (telemetry.cavitationSigma > 0.065f || vib > 4.0f)
                    {
                        rawAnomaly = Mathf.Max(rawAnomaly, 74f);
                        diagnosedFailureMode = "Francis Runner Cavitation Pitting & Blade Erosion";
                        latestDiagnosticSummary = $"WARNING: High Thoma cavitation index (σ: {telemetry.cavitationSigma:F3}). Severe micro-implosion pitting on runner blades.";
                        prescriptiveRecommendation = "AR ACTION: Dewater scroll case. Perform laser surface profilometry on runner blade trailing edges.";
                    }
                    else if (telemetry.faultPressureDropOffset > 5f)
                    {
                        rawAnomaly = Mathf.Max(rawAnomaly, 58f);
                        diagnosedFailureMode = "Wicket Gate Hydraulic Servo Actuator Jam";
                        latestDiagnosticSummary = $"ADVISORY: Wicket gate opening ({telemetry.wicketGateOpeningPct:F0}%) flow mismatch across stay ring.";
                        prescriptiveRecommendation = "AR ACTION: Inspect wicket gate shear pin linkages and hydraulic servo cylinders.";
                    }
                    else
                    {
                        diagnosedFailureMode = "None (Nominal)";
                        latestDiagnosticSummary = "Hydro turbine runner operating at peak hydraulic efficiency (91.4% net).";
                        prescriptiveRecommendation = "Grid synchronization nominal at 375 RPM. No cavitation detected.";
                    }
                    break;

                case RealTurbineType.WindTurbine_HAWT:
                    if (telemetry.gearboxOilTempC > 74f || vib > 3.8f)
                    {
                        rawAnomaly = Mathf.Max(rawAnomaly, 80f);
                        diagnosedFailureMode = "Planetary Gearbox Bearing Pitting & Micropitting";
                        latestDiagnosticSummary = $"CRITICAL: Nacelle gearbox intermediate stage bearing temperature: {telemetry.gearboxOilTempC:F1}°C (Max 68°C). High gear mesh vibration.";
                        prescriptiveRecommendation = "AR ACTION: Engage mechanical rotor lock. Replace gearbox lube filter and inspect planetary gears.";
                    }
                    else if (telemetry.faultPressureDropOffset > 5f)
                    {
                        rawAnomaly = Mathf.Max(rawAnomaly, 54f);
                        diagnosedFailureMode = "Blade Aerodynamic Imbalance / Pitch Actuator Slip";
                        latestDiagnosticSummary = $"WARNING: 1P cyclic aerodynamic imbalance detected across 3 blades. Pitch angle: {telemetry.bladePitchAngleDeg:F1}°.";
                        prescriptiveRecommendation = "AR ACTION: Re-calibrate blade pitch encoder and inspect leading-edge tape erosion.";
                    }
                    else
                    {
                        diagnosedFailureMode = "None (Nominal)";
                        latestDiagnosticSummary = "Wind turbine operating along power curve. Tip Speed Ratio (7.8) optimal.";
                        prescriptiveRecommendation = "Active generation synchronized at 5.0 MW capacity. All pitch drives nominal.";
                    }
                    break;
            }

            anomalyScore = Mathf.Lerp(anomalyScore, rawAnomaly, Time.deltaTime * 3.5f);
            float targetHealth = Mathf.Clamp(100f - anomalyScore, 5f, 100f);
            overallHealthIndex = Mathf.Lerp(overallHealthIndex, targetHealth, Time.deltaTime * 3.5f);

            // RUL dynamic curve
            if (diagnosedFailureMode != "None (Nominal)")
            {
                float degRate = (anomalyScore / 100f) * 12500f;
                remainingUsefulLifeHours = Mathf.Max(48f, 20000f - degRate);
            }
            else
            {
                remainingUsefulLifeHours = Mathf.Lerp(remainingUsefulLifeHours, 18500f, Time.deltaTime * 0.5f);
            }

            // Health Status
            if (overallHealthIndex >= 90f) healthStatus = HealthStatus.Optimal;
            else if (overallHealthIndex >= 75f) healthStatus = HealthStatus.Good;
            else if (overallHealthIndex >= 55f) healthStatus = HealthStatus.Advisory;
            else if (overallHealthIndex >= 30f) healthStatus = HealthStatus.CriticalAlert;
            else healthStatus = HealthStatus.EmergencyTrip;
        }
    }
}

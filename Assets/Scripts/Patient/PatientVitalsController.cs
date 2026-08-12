// =========================================================================
// FILE: PatientVitalsController.cs
// PURPOSE: Manages live vital signs for a patient. Baseline comes from the
//          current DiseaseStage. VitalModifiers from interventions stack
//          additively on top. Expired modifiers are removed automatically.
//
// DESIGN DECISIONS (MVP scope):
//   - Additive stacking, no synergistic effects (drug A + drug B ≠ special case)
//   - No ramp curve — effects apply instantly on administration
//   - No physiological variance/drift in this controller — that belongs in
//     the monitor display layer (add ±variance jitter there, not here)
//   - No temperature tracking in modifiers yet (no drugs in MVP affect it)
//   - durationOfEffect = 0 means "permanent until stage change or manual clear"
//
// FUTURE: Replace flat deltas with a concentration-based model where each
// drug has an absorption rate, half-life, and clearance. That's a separate
// system — this controller's public API (SetBaseline, ApplyModifiers, 
// effective* fields) wouldn't change, only the internal recalculation would.
// =========================================================================

using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(PatientController))]
public class PatientVitalsController : MonoBehaviour
{
    // ─────────────────────────────────────────────────
    // BASELINE — set from DiseaseStage when stage changes
    // Hidden in inspector because it's driven by code, not authored
    // ─────────────────────────────────────────────────
    [HideInInspector] public int baselineHeartRate;
    [HideInInspector] public int baselineSystolicBP;
    [HideInInspector] public int baselineDiastolicBP;
    [HideInInspector] public float baselineOxygenSaturation;
    [HideInInspector] public int baselineRespiratoryRate;

    // ─────────────────────────────────────────────────
    // EFFECTIVE VALUES — what the monitor actually displays
    // = baseline + sum of all active modifier deltas
    // Public so the monitor UI can read them directly
    // ─────────────────────────────────────────────────
    [Header("Effective Vitals (read by monitor UI)")]
    public int effectiveHeartRate;
    public int effectiveSystolicBP;
    public int effectiveDiastolicBP;
    public float effectiveOxygenSaturation;
    public int effectiveRespiratoryRate;

    // Active modifier stack. Each entry tracks when it was applied
    // so we can expire it based on durationOfEffect.
    private List<(VitalModifier mod, float appliedAt)> activeModifiers = new List<(VitalModifier mod, float appliedAt)>();

    /// <summary>
    /// Call this when the patient enters a new disease stage.
    /// Updates baseline vitals and keeps active modifiers intact
    /// (drugs given in the previous stage are still in the system).
    /// </summary>
    public void SetBaseline(DiseaseStage stage)
    {
        if (stage == null)
        {
            Debug.LogWarning($"[PatientVitalsController] SetBaseline called with null stage on {gameObject.name}");
            return;
        }

        baselineHeartRate = stage.heartRate;
        baselineSystolicBP = stage.systolicBP;
        baselineDiastolicBP = stage.diastolicBP;
        baselineOxygenSaturation = stage.oxygenSaturation;
        baselineRespiratoryRate = stage.respiratoryRate;

        Recalculate();
    }

    /// <summary>
    /// Called by InterventionExecutor after all safety checks pass.
    /// Adds the intervention's vital modifiers to the active stack.
    /// </summary>
    public void ApplyModifiers(List<VitalModifier> modifiers)
    {
        if (modifiers == null || modifiers.Count == 0) return;

        float now = Time.time;
        foreach (var mod in modifiers)
        {
            activeModifiers.Add((mod, now));
        }

        Recalculate();
    }

    private void Update()
    {
        // Expire modifiers whose duration has elapsed
        bool anyExpired = false;
        float now = Time.time;

        for (int i = activeModifiers.Count - 1; i >= 0; i--)
        {
            var (mod, appliedAt) = activeModifiers[i];
            // durationOfEffect = 0 means permanent — skip expiration check
            if (mod.durationOfEffect > 0f && (now - appliedAt) > mod.durationOfEffect)
            {
                activeModifiers.RemoveAt(i);
                anyExpired = true;
            }
        }

        if (anyExpired)
        {
            Recalculate();
        }
    }

    /// <summary>
    /// Recomputes effective vitals from baseline + all active modifier deltas.
    /// Called after: SetBaseline, ApplyModifiers, or any modifier expires.
    /// </summary>
    private void Recalculate()
    {
        int hrDelta = 0;
        int sysDelta = 0;
        int diaDelta = 0;
        float spo2Delta = 0f;
        int rrDelta = 0;

        foreach (var (mod, _) in activeModifiers)
        {
            hrDelta += mod.heartRateChange;
            sysDelta += mod.systolicBPChange;
            diaDelta += mod.diastolicBPChange;
            spo2Delta += mod.oxygenSaturationChange;
            rrDelta += mod.respiratoryRateChange;
        }

        // Apply deltas and clamp to physically plausible ranges.
        // These clamps prevent UI from showing "HR: -5" or "SpO2: 112%"
        // which would break immersion even if it's just a math edge case.
        effectiveHeartRate = Mathf.Max(0, baselineHeartRate + hrDelta);
        effectiveSystolicBP = Mathf.Max(0, baselineSystolicBP + sysDelta);
        effectiveDiastolicBP = Mathf.Max(0, baselineDiastolicBP + diaDelta);
        effectiveOxygenSaturation = Mathf.Clamp(baselineOxygenSaturation + spo2Delta, 0f, 100f);
        effectiveRespiratoryRate = Mathf.Max(0, baselineRespiratoryRate + rrDelta);

        // Sanity check: diastolic should not exceed systolic
        // If a modifier combo inverts them, clamp diastolic to systolic - 5
        if (effectiveDiastolicBP >= effectiveSystolicBP)
        {
            effectiveDiastolicBP = Mathf.Max(0, effectiveSystolicBP - 5);
        }
    }

    /// <summary>
    /// Clears all active modifiers and recalculates.
    /// Call when starting a new patient/case to ensure no residual drug effects.
    /// </summary>
    public void ClearAllModifiers()
    {
        activeModifiers.Clear();
        Recalculate();
    }

    /// <summary>
    /// Returns how many modifiers are currently active. Useful for debug UI.
    /// </summary>
    public int ActiveModifierCount => activeModifiers.Count;
}
using System.Collections.Generic;
using System.Linq;

public static class SafetyPreconditionChecker
{
    public struct PrecondResult
    {
        public bool allChecked;   // has a lab result been recorded for every precondition?
        public bool allSafe;      // of the ones checked, are they all within threshold?
        public List<LabSafetyPrecondition> unchecked_;
        public List<LabSafetyPrecondition> violated;
    }

    public static PrecondResult Check(List<LabSafetyPrecondition> preconditions, PatientController patient)
    {
        var result = new PrecondResult
        {
            allChecked = true, allSafe = true,
            unchecked_ = new List<LabSafetyPrecondition>(),
            violated = new List<LabSafetyPrecondition>()
        };
        if (preconditions == null || preconditions.Count == 0) return result;

        var labResults = PlayerLabResults.Instance?.GetResultsFor(patient) ?? new List<LabPanelResult>();

        foreach (var precond in preconditions)
        {
            ComponentResult match = null;
            foreach (var panel in labResults)
            {
                match = panel.componentResults.Find(c => c.componentTemplate == precond.requiredTest);
                if (match != null) break;
            }

            if (match == null || !float.TryParse(match.patientValue, out float value))
            {
                result.allChecked = false;
                result.unchecked_.Add(precond);
                continue;
            }

            bool ok = precond.comparison switch
            {
                ComparisonType.LessThan => value < precond.thresholdValue,
                ComparisonType.LessThanOrEqual => value <= precond.thresholdValue,
                ComparisonType.GreaterThan => value > precond.thresholdValue,
                ComparisonType.GreaterThanOrEqual => value >= precond.thresholdValue,
                _ => true
            };
            if (!ok)
            {
                result.allSafe = false;
                result.violated.Add(precond);
            }
        }
        return result;
    }

    // Shared by InterventionFlowBuilder and ImagingFlowBuilder — one place to define
    // "has this patient already had X done" so both gates stay consistent.
    public static bool HasPriorIntervention(PatientController patient, InterventionData required)
    {
        if (required == null) return true;
        var history = PlayerInterventionHistory.Instance?.GetHistoryFor(patient) ?? new List<AdministeredIntervention>();
        return history.Exists(h => h.intervention == required);
    }

    public static InterventionData FindMissingPriorIntervention(PatientController patient, List<InterventionData> required)
    {
        if (required == null) return null;
        return required.Find(req => !HasPriorIntervention(patient, req));
    }
}
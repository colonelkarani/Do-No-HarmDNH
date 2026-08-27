using System.Collections.Generic;

public interface ISafetyPreconditionChecker
{
    SafetyPreconditionChecker.PrecondResult Check(List<LabSafetyPrecondition> preconditions, PatientController patient);
    bool HasPriorIntervention(PatientController patient, InterventionData required);
    InterventionData FindMissingPriorIntervention(PatientController patient, List<InterventionData> required);
}

public class SafetyPreconditionChecker : ISafetyPreconditionChecker
{
    public struct PrecondResult
    {
        public bool allChecked;
        public bool allSafe;
        public List<LabSafetyPrecondition> unchecked_;
        public List<LabSafetyPrecondition> violated;
    }

    private readonly IPlayerLabResults _labResults;
    private readonly IPlayerInterventionHistory _interventionHistory;

    public SafetyPreconditionChecker(IPlayerLabResults labResults, IPlayerInterventionHistory interventionHistory)
    {
        _labResults = labResults;
        _interventionHistory = interventionHistory;
    }

    public PrecondResult Check(List<LabSafetyPrecondition> preconditions, PatientController patient)
    {
        var result = new PrecondResult
        {
            allChecked = true, allSafe = true,
            unchecked_ = new List<LabSafetyPrecondition>(),
            violated = new List<LabSafetyPrecondition>()
        };
        if (preconditions == null || preconditions.Count == 0) return result;

        var labResults = _labResults.GetResultsFor(patient);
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

    public bool HasPriorIntervention(PatientController patient, InterventionData required)
    {
        if (required == null) return true;
        var history = _interventionHistory.GetHistoryFor(patient);
        return history.Exists(h => h.intervention == required);
    }

    public InterventionData FindMissingPriorIntervention(PatientController patient, List<InterventionData> required)
    {
        if (required == null) return null;
        return required.Find(req => !HasPriorIntervention(patient, req));
    }
}

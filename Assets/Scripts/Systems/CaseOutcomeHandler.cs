using System.Collections.Generic;
using UnityEngine;

public static class CaseOutcomeHandler
{

    public static event System.Action<PatientCondition> OnCaseClosed;


    public struct DiagnosisScore
    {
        public int correctCount;
        public int missedCount;
        public int falsePositiveCount;
    }

    public static DiagnosisScore EvaluateDiagnosis(PatientController patient, PlayerDiagnosisLogic diagnosisLogic, PlayerStats stats)
    {
        var score = new DiagnosisScore();
        if (patient.condition == null || diagnosisLogic == null) return score;

        List<DifferentialData> trueSet = patient.condition.trueDiagnoses;
        List<DifferentialData> pickedSet = diagnosisLogic.activeDifferentials.ConvertAll(w => w.data);

        foreach (var trueDiff in trueSet)
        {
            if (pickedSet.Contains(trueDiff)) score.correctCount++;
            else score.missedCount++;
        }
        foreach (var picked in pickedSet)
        {
            if (!trueSet.Contains(picked)) score.falsePositiveCount++;
        }

        int reputationDelta = (score.correctCount * 5) - (score.missedCount * 10) - (score.falsePositiveCount * 5);
        stats?.ApplyPenalty(reputationDelta, 0);
        return score;
    }

    public static void CloseCase(PatientController patient)
    {
        PatientCondition endedCondition = patient.condition;

        PlayerLabOrders.Instance?.ClearForPatient(patient);
        PlayerInterventionHistory.Instance?.ClearForPatient(patient);
        PlayerLabResults.Instance?.ClearForPatient(patient);
        PlayerImagingResults.Instance?.ClearForPatient(patient);
        PlayerTabletHistory.Instance?.ClearForPatient(patient);
        PlayerTabletExam.Instance?.ClearForPatient(patient);
        if (patient.currentStation != null)
            patient.currentStation.Release(patient);

        OnCaseClosed?.Invoke(endedCondition);
    }
}
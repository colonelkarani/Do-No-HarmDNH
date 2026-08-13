using System.Collections.Generic;
using UnityEngine;

public class CaseOutcomeHandler : MonoBehaviour
{
    public static CaseOutcomeHandler Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public struct DiagnosisScore
    {
        public int correctCount;
        public int missedCount;
        public int falsePositiveCount;
    }

    public DiagnosisScore EvaluateDiagnosis(PatientController patient, PlayerDiagnosisLogic diagnosisLogic, PlayerStats stats)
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

        // Placeholder weighting — tune once you have real scoring targets.
        int reputationDelta = (score.correctCount * 5) - (score.missedCount * 10) - (score.falsePositiveCount * 5);
        stats?.ApplyPenalty(reputationDelta, 0);

        return score;
    }

    public void CloseCase(PatientController patient)
    {
        PlayerLabOrders.Instance?.ClearForPatient(patient);
        PlayerInterventionHistory.Instance?.ClearForPatient(patient);
        PlayerLabResults.Instance?.ClearForPatient(patient);
        PlayerImagingResults.Instance?.ClearForPatient(patient);
        PlayerTabletHistory.Instance?.ClearForPatient(patient);
        PlayerTabletExam.Instance?.ClearForPatient(patient);

        if (patient.currentStation != null)
            patient.currentStation.Release(patient);

        // Hook point: despawn / respawn / queue next patient. Not built yet — deliberately scoped out.
    }
}
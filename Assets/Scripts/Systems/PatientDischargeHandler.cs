using UnityEngine;

public static class PatientDischargeHandler
{
    public static void HandleDischarge(PatientController patient, StationType via)
    {
        if (patient == null) return;

        var player = patient.AssignedPlayer;
        if (player != null)
        {
            var diagnosisLogic = player.GetComponent<PlayerDiagnosisLogic>();
            var stats = player.GetComponent<PlayerStats>();
            var score = CaseOutcomeHandler.EvaluateDiagnosis(patient, diagnosisLogic, stats);
            string verb = via == StationType.Surgery ? "sent to surgery" : "discharged";
            WarningUI.Instance?.ShowWarning(
                $"{patient.name} {verb}: {score.correctCount} correct, {score.missedCount} missed, {score.falsePositiveCount} incorrect.");
            diagnosisLogic?.Clear();
        }
        else
        {
            Debug.LogWarning($"{patient.name} reached {via} station with no assigned player — skipping diagnosis scoring.");
        }

        CaseOutcomeHandler.CloseCase(patient);
        Object.Destroy(patient.gameObject);
    }
}
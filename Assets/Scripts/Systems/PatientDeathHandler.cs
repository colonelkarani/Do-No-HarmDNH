using UnityEngine;

public static class PatientDeathHandler
{
    public static void HandleDeath(PatientController patient)
    {
        Debug.Log($"[Death] {patient.name} has died.");
        var diagnosisLogic = UnityEngine.Object.FindFirstObjectByType<PlayerDiagnosisLogic>();
        diagnosisLogic?.Clear();
        CaseOutcomeHandler.CloseCase(patient);
    }
}
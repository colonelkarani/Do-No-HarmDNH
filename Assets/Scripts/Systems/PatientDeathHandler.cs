using UnityEngine;

public class PatientDeathHandler : MonoBehaviour
{
    public static PatientDeathHandler Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

 public void HandleDeath(PatientController patient)
{
    Debug.Log($"[Death] {patient.name} has died.");

    var diagnosisLogic = FindFirstObjectByType<PlayerDiagnosisLogic>(); // single-player assumption, same pattern PatientInteract already uses
    diagnosisLogic?.Clear();

    CaseOutcomeHandler.Instance?.CloseCase(patient);
}
}
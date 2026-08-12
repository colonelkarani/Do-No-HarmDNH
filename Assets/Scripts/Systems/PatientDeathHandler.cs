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
        // Hook point: reputation penalty, burnout increase, end-of-shift report entry, etc.
        // Deliberately left thin — this is a notification point, not a scoring system.
    }
}
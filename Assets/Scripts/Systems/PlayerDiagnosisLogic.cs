using UnityEngine;
using System.Collections.Generic;

public class PlayerDiagnosisLogic : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag your MasterDiseaseList ScriptableObject here")]
    public DifferentialDatabase globalDatabase;

    // The list the player is actively building during the case
    public List<WorkingDifferential> activeDifferentials = new List<WorkingDifferential>();

    /// <summary>
    /// Called by the UI when the player clicks "Add Differential"
    /// </summary>
    public void AddDifferential(DifferentialData dataToAdd)
    {
        // Don't add duplicates
        if (IsAlreadyAdded(dataToAdd)) return;

        WorkingDifferential newWorking = new WorkingDifferential
        {
            data = dataToAdd,
            reasons = new List<DifferentialReason>()
        };

        activeDifferentials.Add(newWorking);
        Debug.Log($"[Diagnosis] Added: {dataToAdd.diagnosisName}");
    }

    /// <summary>
    /// Called by the UI when the player clicks "Remove Differential"
    /// </summary>
    public void RemoveDifferential(DifferentialData dataToRemove)
    {
        for (int i = 0; i < activeDifferentials.Count; i++)
        {
            if (activeDifferentials[i].data == dataToRemove)
            {
                activeDifferentials.RemoveAt(i);
                Debug.Log($"[Diagnosis] Removed: {dataToRemove.diagnosisName}");
                return;
            }
        }
    }

    /// <summary>
    /// Called by the UI when the player logs a finding for a specific differential
    /// </summary>
    public void AddReasonTo(DifferentialData targetDifferential, string findingText, bool isPositive)
    {
        WorkingDifferential target = activeDifferentials.Find(d => d.data == targetDifferential);
        if (target == null) return;

        DifferentialReason newReason = new DifferentialReason
        {
            findingText = findingText,
            isPositiveFinding = isPositive
        };

        target.reasons.Add(newReason);
        
        string type = isPositive ? "POSITIVE" : "NEGATIVE";
        Debug.Log($"[Diagnosis] Logged {type} for {targetDifferential.diagnosisName}: {findingText}");
    }

    private bool IsAlreadyAdded(DifferentialData data)
    {
        return activeDifferentials.Exists(d => d.data == data);
    }

    public void Clear()
{
    activeDifferentials.Clear();
}
}

// =========================================================================
// THESE CLASSES STORE WHAT THE PLAYER IS THINKING
// =========================================================================

[System.Serializable]
public class WorkingDifferential
{
    public DifferentialData data; // The disease from your database
    public List<DifferentialReason> reasons; // Why the player thinks this
}

[System.Serializable]
public class DifferentialReason
{
    [TextArea(2, 3)]
    public string findingText; // e.g., "RUQ Tenderness" or "Normal WBC count"
    public bool isPositiveFinding; // True = supports diagnosis, False = rules it out
}
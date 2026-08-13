using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tracks every intervention administered to every patient this session. Three jobs:
///  1. Lets DrugInteractionRule checks know what's currently "in" the patient (GetActiveDrugs).
///  2. Lets AdverseTrigger resolution know if this exact intervention was already given this stage.
///  3. Feeds the Tablet's future "Treatment" tab, same way PlayerTabletHistory feeds the History tab.
/// </summary>
public class PlayerInterventionHistory : MonoBehaviour
{
    public static PlayerInterventionHistory Instance { get; private set; }

    private readonly Dictionary<PatientController, List<AdministeredIntervention>> records =
        new Dictionary<PatientController, List<AdministeredIntervention>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public AdministeredIntervention LogAdministration(PatientController patient, InterventionData intervention, int stageIndexAtAdministration)
    {
        if (!records.TryGetValue(patient, out var list))
        {
            list = new List<AdministeredIntervention>();
            records[patient] = list;
        }

        var entry = new AdministeredIntervention
        {
            intervention = intervention,
            stageIndexAtAdministration = stageIndexAtAdministration,
            gameTimeAdministered = Time.time
        };
        list.Add(entry);
        return entry;
    }

    public List<AdministeredIntervention> GetHistoryFor(PatientController patient)
    {
        return records.TryGetValue(patient, out var list) ? list : new List<AdministeredIntervention>();
    }

    /// <summary>
    /// Every drug administered THIS ENCOUNTER that's still within its remainsActiveForSeconds window.
    /// Does NOT include home medications - merge with PatientProfile.currentHomeMedications at the
    /// call site to get the full "everything currently in this patient" picture for interaction checks.
    /// </summary>
    public List<InterventionData> GetActiveDrugs(PatientController patient)
    {
        var active = new List<InterventionData>();
        if (!records.TryGetValue(patient, out var list)) return active;

        foreach (var entry in list)
        {
            if (entry.intervention == null) continue;
            float activeWindow = entry.intervention.remainsActiveForSeconds;
            if (activeWindow <= 0f) continue; // instantaneous/procedural - never "in system"
            if (Time.time - entry.gameTimeAdministered <= activeWindow)
                active.Add(entry.intervention);
        }
        return active;
    }

    public bool WasAdministeredThisStage(PatientController patient, InterventionData intervention, int stageIndex)
    {
        if (!records.TryGetValue(patient, out var list)) return false;
        return list.Exists(e => e.intervention == intervention && e.stageIndexAtAdministration == stageIndex);
    }

    public void ClearForPatient(PatientController patient)
    {
        records.Remove(patient);
    }

    public int CountActiveDoses(PatientController patient, InterventionData intervention)
    {
        if (!records.TryGetValue(patient, out var list)) return 0;
        int count = 0;
        foreach (var entry in list)
        {
            if (entry.intervention != intervention) continue;
            if (intervention.remainsActiveForSeconds <= 0f) continue;
            if (Time.time - entry.gameTimeAdministered <= intervention.remainsActiveForSeconds)
                count++;
        }
        return count;
    }
}

[System.Serializable]
public class AdministeredIntervention
{
    public InterventionData intervention;
    public int stageIndexAtAdministration;
    public float gameTimeAdministered;
}
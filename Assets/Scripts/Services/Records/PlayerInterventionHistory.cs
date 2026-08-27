using System.Collections.Generic;
using UnityEngine;

public interface IPlayerInterventionHistory
{
    AdministeredIntervention LogAdministration(PatientController patient, InterventionData intervention, int stageIndexAtAdministration);
    List<AdministeredIntervention> GetHistoryFor(PatientController patient);
    List<InterventionData> GetActiveDrugs(PatientController patient);
    bool WasAdministeredThisStage(PatientController patient, InterventionData intervention, int stageIndex);
    void ClearForPatient(PatientController patient);
    int CountActiveDoses(PatientController patient, InterventionData intervention);
}

public class PlayerInterventionHistory : IPlayerInterventionHistory
{
    private readonly Dictionary<PatientController, List<AdministeredIntervention>> _records = new();

    public AdministeredIntervention LogAdministration(PatientController patient, InterventionData intervention, int stageIndexAtAdministration)
    {
        if (!_records.TryGetValue(patient, out var list))
            _records[patient] = list = new List<AdministeredIntervention>();

        var entry = new AdministeredIntervention
        {
            intervention = intervention,
            stageIndexAtAdministration = stageIndexAtAdministration,
            gameTimeAdministered = Time.time
        };
        list.Add(entry);
        return entry;
    }

    public List<AdministeredIntervention> GetHistoryFor(PatientController patient) =>
        _records.TryGetValue(patient, out var list) ? list : new List<AdministeredIntervention>();

    public List<InterventionData> GetActiveDrugs(PatientController patient)
    {
        var active = new List<InterventionData>();
        if (!_records.TryGetValue(patient, out var list)) return active;
        foreach (var entry in list)
        {
            if (entry.intervention == null) continue;
            float activeWindow = entry.intervention.remainsActiveForSeconds;
            if (activeWindow <= 0f) continue;
            if (Time.time - entry.gameTimeAdministered <= activeWindow)
                active.Add(entry.intervention);
        }
        return active;
    }

    public bool WasAdministeredThisStage(PatientController patient, InterventionData intervention, int stageIndex)
    {
        if (!_records.TryGetValue(patient, out var list)) return false;
        return list.Exists(e => e.intervention == intervention && e.stageIndexAtAdministration == stageIndex);
    }

    public void ClearForPatient(PatientController patient) => _records.Remove(patient);

    public int CountActiveDoses(PatientController patient, InterventionData intervention)
    {
        if (!_records.TryGetValue(patient, out var list)) return 0;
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
using System.Collections.Generic;
using UnityEngine;

public class PlayerImagingResults : MonoBehaviour
{
    public static PlayerImagingResults Instance { get; private set; }

    private Dictionary<PatientController, List<ImagingResult>> results = new Dictionary<PatientController, List<ImagingResult>>();
    private Dictionary<PatientController, HashSet<ImagingRequestTemplate>> ordered = new Dictionary<PatientController, HashSet<ImagingRequestTemplate>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public bool WasOrdered(PatientController patient, ImagingRequestTemplate request)
    {
        return ordered.TryGetValue(patient, out var set) && set.Contains(request);
    }

    public void AddResult(PatientController patient, ImagingResult result)
    {
        if (!ordered.TryGetValue(patient, out var set)) { set = new HashSet<ImagingRequestTemplate>(); ordered[patient] = set; }
        set.Add(result.requestTemplate);

        if (!results.TryGetValue(patient, out var list)) { list = new List<ImagingResult>(); results[patient] = list; }
        list.Add(result);
    }

    public void ClearForPatient(PatientController patient)
{
    results.Remove(patient);
    ordered.Remove(patient);
}

    public List<ImagingResult> GetResultsFor(PatientController patient)
    {
        return results.TryGetValue(patient, out var list) ? list : new List<ImagingResult>();
    }
}
using System.Collections.Generic;

public interface IPlayerImagingResults
{
    bool WasOrdered(PatientController patient, ImagingRequestTemplate request);
    void AddResult(PatientController patient, ImagingResult result);
    List<ImagingResult> GetResultsFor(PatientController patient);
    void ClearForPatient(PatientController patient);
}

public class PlayerImagingResults : IPlayerImagingResults
{
    private readonly Dictionary<PatientController, List<ImagingResult>> _results = new();
    private readonly Dictionary<PatientController, HashSet<ImagingRequestTemplate>> _ordered = new();

    public bool WasOrdered(PatientController patient, ImagingRequestTemplate request) =>
        _ordered.TryGetValue(patient, out var set) && set.Contains(request);

    public void AddResult(PatientController patient, ImagingResult result)
    {
        if (!_ordered.TryGetValue(patient, out var set)) _ordered[patient] = set = new HashSet<ImagingRequestTemplate>();
        set.Add(result.requestTemplate);
        if (!_results.TryGetValue(patient, out var list)) _results[patient] = list = new List<ImagingResult>();
        list.Add(result);
    }

    public void ClearForPatient(PatientController patient)
    {
        _results.Remove(patient);
        _ordered.Remove(patient);
    }

    public List<ImagingResult> GetResultsFor(PatientController patient) =>
        _results.TryGetValue(patient, out var list) ? list : new List<ImagingResult>();
}

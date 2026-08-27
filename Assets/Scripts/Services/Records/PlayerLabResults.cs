using System.Collections.Generic;

public interface IPlayerLabResults
{
    void AddResult(PatientController patient, LabPanelResult result);
    List<LabPanelResult> GetResultsFor(PatientController patient);
    void ClearForPatient(PatientController patient);
}

public class PlayerLabResults : IPlayerLabResults
{
    private readonly Dictionary<PatientController, List<LabPanelResult>> _processedResults = new();

    public void AddResult(PatientController patient, LabPanelResult result)
    {
        if (!_processedResults.TryGetValue(patient, out var list))
            _processedResults[patient] = list = new List<LabPanelResult>();
        list.Add(result);
    }

    public List<LabPanelResult> GetResultsFor(PatientController patient) =>
        _processedResults.TryGetValue(patient, out var list) ? list : new List<LabPanelResult>();

    public void ClearForPatient(PatientController patient) => _processedResults.Remove(patient);
}

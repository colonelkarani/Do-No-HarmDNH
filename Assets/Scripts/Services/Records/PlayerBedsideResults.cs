using System.Collections.Generic;
using UnityEngine;

public interface IPlayerBedsideResults
{
    void AddResult(PatientController patient, BedsideTestData test, string value, bool isAbnormal, Sprite resultImage = null, string clinicalNote = "");
    void AddPanelResult(PatientController patient, BedsideTestData test, List<BedsideComponentResult> componentResults);
    List<BedsideTestResult> GetResultsFor(PatientController patient);
    void ClearForPatient(PatientController patient);
    bool HasPerformed(PatientController patient, BedsideTestData test);
}

// NOTE: this used to be fetched via player.GetComponent<PlayerBedsideResults>()
// off whichever PlayerController FindFirstObjectByType() happened to return -
// itself a hidden single-player assumption. It now lives in GameServices
// alongside the other patient-chart record stores, which is both simpler
// and correct once there's more than one player/doctor in a session.
public class PlayerBedsideResults : IPlayerBedsideResults
{
    private readonly Dictionary<PatientController, List<BedsideTestResult>> _results = new();

    public void AddResult(PatientController patient, BedsideTestData test, string value, bool isAbnormal, Sprite resultImage = null, string clinicalNote = "")
    {
        if (patient == null || test == null) return;
        if (!_results.TryGetValue(patient, out var list)) _results[patient] = list = new List<BedsideTestResult>();
        list.Add(new BedsideTestResult
        {
            test = test,
            patientValue = value,
            isAbnormal = isAbnormal,
            resultImage = resultImage,
            clinicalNote = clinicalNote
        });
    }

    public void AddPanelResult(PatientController patient, BedsideTestData test, List<BedsideComponentResult> componentResults)
    {
        if (patient == null || test == null) return;
        if (!_results.TryGetValue(patient, out var list)) _results[patient] = list = new List<BedsideTestResult>();
        list.Add(new BedsideTestResult { test = test, componentResults = componentResults });
    }

    public List<BedsideTestResult> GetResultsFor(PatientController patient) =>
        patient != null && _results.TryGetValue(patient, out var list) ? list : new List<BedsideTestResult>();

    public void ClearForPatient(PatientController patient)
    {
        if (patient != null) _results.Remove(patient);
    }

    public bool HasPerformed(PatientController patient, BedsideTestData test)
    {
        if (patient == null || test == null) return false;
        return _results.TryGetValue(patient, out var list) && list.Exists(r => r.test == test);
    }
}

[System.Serializable]
public class BedsideTestResult
{
    public BedsideTestData test;
    public string patientValue;
    public bool isAbnormal;
    [TextArea(1, 2)] public string clinicalNote;
    public Sprite resultImage;
    public List<BedsideComponentResult> componentResults = new List<BedsideComponentResult>();
}

[System.Serializable]
public class BedsideComponentResult
{
    public BedsideComponentTemplate componentTemplate;
    public string patientValue;
    public bool isAbnormal;
}

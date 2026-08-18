using System.Collections.Generic;
using UnityEngine;

public class PlayerBedsideResults : MonoBehaviour
{
    private Dictionary<PatientController, List<BedsideTestResult>> results =
        new Dictionary<PatientController, List<BedsideTestResult>>();

    public void AddResult(PatientController patient, BedsideTestData test, string value, bool isAbnormal,
        Sprite resultImage = null, string clinicalNote = "")
    {
        if (patient == null || test == null)
        {
            Debug.LogWarning("Cannot add result: patient or test is null.");
            return;
        }

        if (!results.TryGetValue(patient, out var list))
        {
            list = new List<BedsideTestResult>();
            results[patient] = list;
        }

        list.Add(new BedsideTestResult
        {
            test = test,
            patientValue = value,
            isAbnormal = isAbnormal,
            resultImage = resultImage,
            clinicalNote = clinicalNote
        });

        Debug.Log($"[Bedside] Added result for {patient.name}: {test.testName} = {value}");
    }

    public List<BedsideTestResult> GetResultsFor(PatientController patient)
    {
        if (patient == null) return new List<BedsideTestResult>();
        return results.TryGetValue(patient, out var list) ? list : new List<BedsideTestResult>();
    }

    public void ClearForPatient(PatientController patient)
    {
        if (patient != null) results.Remove(patient);
    }

    public bool HasPerformed(PatientController patient, BedsideTestData test)
    {
        if (patient == null || test == null) return false;
        if (!results.TryGetValue(patient, out var list)) return false;
        return list.Exists(r => r.test == test);
    }
}

[System.Serializable]
public class BedsideTestResult
{
    public BedsideTestData test;
    public string patientValue;
    public bool isAbnormal;
    [TextArea(1, 2)] public string clinicalNote;

    [Header("Visual Result (optional — e.g. ECG trace, wound photo)")]
    public Sprite resultImage;
}
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Stores bedside test results per patient.
/// This is a plain component that MUST be retrieved via a reference.
/// No static Instance – we inject it where needed.
/// </summary>
public class PlayerBedsideResults : MonoBehaviour
{
    // The dictionary is private – only this class modifies it.
    private Dictionary<PatientController, List<BedsideTestResult>> results = 
        new Dictionary<PatientController, List<BedsideTestResult>>();

    // ---- Public API ----

    /// <summary>
    /// Add a single result for a patient.
    /// </summary>
    public void AddResult(PatientController patient, BedsideTestData test, string value, bool isAbnormal)
    {
        if (patient == null || test == null)
        {
            Debug.LogWarning("Cannot add result: patient or test is null.");
            return;
        }

        // Lazy-initialize the list for this patient if it doesn't exist
        if (!results.TryGetValue(patient, out var list))
        {
            list = new List<BedsideTestResult>();
            results[patient] = list;
        }

        list.Add(new BedsideTestResult
        {
            test = test,
            patientValue = value,
            isAbnormal = isAbnormal
        });

        Debug.Log($"[Bedside] Added result for {patient.name}: {test.testName} = {value}");
    }

    /// <summary>
    /// Get all results for a patient. Returns an empty list if none exist.
    /// </summary>
    public List<BedsideTestResult> GetResultsFor(PatientController patient)
    {
        if (patient == null) return new List<BedsideTestResult>();
        return results.TryGetValue(patient, out var list) ? list : new List<BedsideTestResult>();
    }

    /// <summary>
    /// Clear all data for a patient (called on discharge or death).
    /// </summary>
    public void ClearForPatient(PatientController patient)
    {
        if (patient != null) results.Remove(patient);
    }

    /// <summary>
    /// Check if a specific test has already been performed on a patient.
    /// Useful to prevent duplicates in the UI.
    /// </summary>
    public bool HasPerformed(PatientController patient, BedsideTestData test)
    {
        if (patient == null || test == null) return false;
        if (!results.TryGetValue(patient, out var list)) return false;
        return list.Exists(r => r.test == test);
    }
}

/// <summary>
/// A single result entry.
/// </summary>
[System.Serializable]
public class BedsideTestResult
{
    public BedsideTestData test;
    public string patientValue;
    public bool isAbnormal;
    [TextArea(1,2)] public string clinicalNote;
}
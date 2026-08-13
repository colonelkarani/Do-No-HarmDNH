using System.Collections.Generic;
using UnityEngine;

public class PlayerLabResults : MonoBehaviour
{
    public static PlayerLabResults Instance { get; private set; }

    private Dictionary<PatientController, List<LabPanelResult>> processedResults
        = new Dictionary<PatientController, List<LabPanelResult>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public void AddResult(PatientController patient, LabPanelResult result)
    {
        if (!processedResults.TryGetValue(patient, out var list))
        {
            list = new List<LabPanelResult>();
            processedResults[patient] = list;
        }
        list.Add(result);
    }

    public List<LabPanelResult> GetResultsFor(PatientController patient)
    {
        return processedResults.TryGetValue(patient, out var list) ? list : new List<LabPanelResult>();
    }

    public void ClearForPatient(PatientController patient) => processedResults.Remove(patient);
}
using UnityEngine;

public class SampleInstance : MonoBehaviour
{
    [Header("Identity")]
    public SampleSourceType sourceType;

    [Tooltip("Which panel this sample was drawn for (set at collection time)")]
    public LabPanelTemplate targetPanel;

    [Header("Provenance")]
    public PatientController sourcePatient;
    public int stageIndexAtCollection;

    [Header("State")]
    public SampleState currentState = SampleState.Collected;
}
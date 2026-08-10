using UnityEngine;
using System.Collections;

public class ImagingProcessor : MonoBehaviour
{
    public static ImagingProcessor Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public void StartImaging(PatientController patient, ImagingRequestTemplate request)
    {
        StartCoroutine(ProcessRoutine(patient, request));
    }

    private IEnumerator ProcessRoutine(PatientController patient, ImagingRequestTemplate request)
    {
        int stageIndex = patient.currentStageIndex;
        yield return new WaitForSeconds(request.processingDuration);

        if (patient == null || patient.condition == null) yield break;
        if (stageIndex < 0 || stageIndex >= patient.condition.stages.Count) yield break;

        DiseaseStage stage = patient.condition.stages[stageIndex];
        ImagingResult result = stage.imagingResults.Find(r => r.requestTemplate == request);

        if (result == null)
        {
            Debug.LogWarning($"No authored ImagingResult for {request.requestName} on {patient.name} at stage {stageIndex}");
            yield break;
        }

        PlayerImagingResults.Instance?.AddResult(patient, result);
        WarningUI.Instance?.ShowWarning($"{request.requestName} results ready.");
    }
}
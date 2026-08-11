using UnityEngine;
using System.Collections;

public class ImagingProcessor : MonoBehaviour
{
    public static ImagingProcessor Instance { get; private set; }

    [Header("Fallback Normal Images")]
public ImagingNormalDatabase normalDatabase;

private IEnumerator ProcessRoutine(PatientController patient, ImagingRequestTemplate request)
{
    int stageIndex = patient.currentStageIndex;
    ProcessingIndicatorUI.Instance?.Show($"Processing {request.requestName} ...");
    yield return new WaitForSeconds(request.processingDuration);
    ProcessingIndicatorUI.Instance?.Hide();

    if (patient == null || patient.condition == null) yield break;
    if (stageIndex < 0 || stageIndex >= patient.condition.stages.Count) yield break;

    DiseaseStage stage = patient.condition.stages[stageIndex];
    ImagingResult authoredResult = stage.imagingResults.Find(r => r.requestTemplate == request);

    ImagingResult finalResult = authoredResult ?? BuildNormalResult(request);

    if (finalResult == null)
    {
        Debug.LogWarning($"No authored result AND no normal fallback for {request.requestName} ({request.modality}/{request.bodyRegion})");
        yield break;
    }

    PlayerImagingResults.Instance?.AddResult(patient, finalResult);
    WarningUI.Instance?.ShowWarning($"{request.requestName} results ready.");
}

private ImagingResult BuildNormalResult(ImagingRequestTemplate request)
{
    var entry = normalDatabase?.GetEntry(request.modality, request.bodyRegion);
    if (entry == null || entry.normalImages.Count == 0) return null;

    Sprite chosen = entry.normalImages[Random.Range(0, entry.normalImages.Count)];

    return new ImagingResult
    {
        requestTemplate = request,
        resultImage = chosen,
        radiologyReport = entry.normalReportText,
        isAbnormal = false
    };
}

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public void StartImaging(PatientController patient, ImagingRequestTemplate request)
    {
        StartCoroutine(ProcessRoutine(patient, request));
    }


}
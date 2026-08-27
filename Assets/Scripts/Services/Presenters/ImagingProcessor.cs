using UnityEngine;
using System.Collections;

public interface IImagingProcessor
{
    void StartImaging(PatientController patient, ImagingRequestTemplate request);
}

// Still a MonoBehaviour (needs StartCoroutine) but no more static Instance -
// it's a normal IServiceConsumer like everything else, wired via GameBootstrapper.
public class ImagingProcessor : MonoBehaviour, IImagingProcessor, IServiceConsumer
{
    [Header("Fallback Normal Images")]
    public ImagingNormalDatabase normalDatabase;

    private IGameServices _services;
    public void Inject(IGameServices services) => _services = services;

    public void StartImaging(PatientController patient, ImagingRequestTemplate request)
    {
        StartCoroutine(ProcessRoutine(patient, request));
    }

    private IEnumerator ProcessRoutine(PatientController patient, ImagingRequestTemplate request)
    {
        int stageIndex = patient.currentStageIndex;
        _services.Processing.Show($"Processing {request.requestName} ...");
        yield return new WaitForSeconds(request.processingDuration);
        _services.Processing.Hide();

        if (patient == null || patient.condition == null) yield break;
        if (stageIndex < 0 || stageIndex >= patient.condition.stages.Count) yield break;

        PatientStage stage = patient.condition.stages[stageIndex];
        ImagingResult authoredResult = stage.imagingResults.Find(r => r.requestTemplate == request);
        ImagingResult finalResult = authoredResult ?? BuildNormalResult(request);

        if (finalResult == null)
        {
            Debug.LogWarning($"No authored result AND no normal fallback for {request.requestName} ({request.modality}/{request.bodyRegion})");
            yield break;
        }

        _services.ImagingResults.AddResult(patient, finalResult);
        _services.Warnings.ShowWarning($"{request.requestName} results ready.");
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
}

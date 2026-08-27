using UnityEngine;
using System.Collections;

public class ExamHotspot : MonoBehaviour, IServiceConsumer
{
    public BodyRegion region;
    [Header("Click Feedback")]
    [SerializeField] private Transform spinnerVisual;
    [SerializeField] private float spinDuration = 5f;
    [SerializeField] private float spinSpeed = 360f;
    private Coroutine spinRoutine;

    private IPatientExaminationService _examination;
    public void Inject(IGameServices services) => _examination = services.Examination;

    public void OnClicked()
    {
        _examination.MoveCameraToRegion(region);
        if (spinnerVisual == null) return;
        if (spinRoutine != null) StopCoroutine(spinRoutine);
        spinRoutine = StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        float elapsed = 0f;
        while (elapsed < spinDuration)
        {
            spinnerVisual.Rotate(Vector3.forward, spinSpeed * Time.deltaTime, Space.Self);
            elapsed += Time.deltaTime;
            yield return null;
        }
        spinRoutine = null;
    }
}

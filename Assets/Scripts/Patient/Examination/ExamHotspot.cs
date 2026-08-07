using UnityEngine;
using System.Collections;

public class ExamHotspot : MonoBehaviour
{
    public BodyRegion region;

    [Header("Click Feedback")]
    [SerializeField] private Transform spinnerVisual; // the child ring/icon under HotspotIcon
    [SerializeField] private float spinDuration = 5f;
    [SerializeField] private float spinSpeed = 360f; // degrees per second

    private Coroutine spinRoutine;

    public void OnClicked()
    {
        PatientExaminationView.Instance.MoveCameraToRegion(region);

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

        Debug.Log("Rotation complete");
        spinRoutine = null;
    }
}
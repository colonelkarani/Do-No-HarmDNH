using UnityEngine;
using Unity.Cinemachine;

public interface IPatientExaminationService
{
    void BeginExamination(Transform patientTransform);
    void MoveCameraToRegion(BodyRegion region);
    void EndExamination(Transform patientTransform);
}

public class PatientExaminationView : MonoBehaviour, IPatientExaminationService
{
    [SerializeField] private CinemachineCamera examCamera;
    [SerializeField] private ExamHotspotClickHandler clickHandler;
    private PatientExamViewpoints currentViewpoints;

    private void Awake()
    {
        examCamera.gameObject.SetActive(false);
    }

    public void BeginExamination(Transform patientTransform)
    {
        currentViewpoints = patientTransform.GetComponent<PatientExamViewpoints>();
        if (currentViewpoints == null)
        {
            Debug.LogError($"{patientTransform.name} has no PatientExamViewpoints!");
            return;
        }
        if (currentViewpoints.hotspotContainer != null)
            currentViewpoints.hotspotContainer.SetActive(true);
        var animator = patientTransform.GetComponent<Animator>();
        if (animator != null) animator.speed = 0f;
        examCamera.gameObject.SetActive(true);
        clickHandler.enabled = true;
        MoveCameraToRegion(currentViewpoints.defaultRegion);
    }

    public void MoveCameraToRegion(BodyRegion region)
    {
        var vp = currentViewpoints?.GetViewpoint(region);
        if (vp == null) return;
        examCamera.Follow = vp.cameraPoint;
        examCamera.LookAt = vp.hotspotMarker;
    }

    public void EndExamination(Transform patientTransform)
    {
        if (currentViewpoints != null && currentViewpoints.hotspotContainer != null)
            currentViewpoints.hotspotContainer.SetActive(false);
        var animator = patientTransform.GetComponent<Animator>();
        if (animator != null) animator.speed = 1f;
        examCamera.gameObject.SetActive(false);
        clickHandler.enabled = false;
        examCamera.Follow = null;
        examCamera.LookAt = null;
        currentViewpoints = null;
    }
}

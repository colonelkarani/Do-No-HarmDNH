using UnityEngine;
using Unity.Cinemachine;

public class PatientExaminationView : MonoBehaviour
{
    public static PatientExaminationView Instance { get; private set; }

    [Header("Scene-placed, reused camera — do NOT instantiate")]
    [SerializeField] private CinemachineCamera examCamera;
    [SerializeField] private ExamHotspotClickHandler clickHandler;

    [SerializeField] private UIManager uIManager;

    private PatientExamViewpoints currentViewpoints;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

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
    if (animator != null) animator.speed = 0f; // freeze current pose — sitting/sleeping stays correct, idle sway stops


        examCamera.gameObject.SetActive(true);
        clickHandler.enabled = true;
        MoveCameraToRegion(currentViewpoints.defaultRegion);
        uIManager.ExaminationIconsToggle(true);
    }

    public void MoveCameraToRegion(BodyRegion region)
    {
        var vp = currentViewpoints?.GetViewpoint(region);
        if (vp == null) return;

        examCamera.Follow = vp.cameraPoint;   // WHERE the camera sits
        examCamera.LookAt = vp.hotspotMarker; // WHAT it aims at
    }

    public void EndExamination(Transform patientTransform)
{
    if (currentViewpoints != null && currentViewpoints.hotspotContainer != null)
        currentViewpoints.hotspotContainer.SetActive(false); // hide hotspots on exit

    var animator = patientTransform.GetComponent<Animator>();
    if (animator != null) animator.speed = 1f; // resume

    examCamera.gameObject.SetActive(false);
    clickHandler.enabled = false;
    examCamera.Follow = null;
    examCamera.LookAt = null;
    currentViewpoints = null;

    uIManager.ExaminationIconsToggle(false);

}

}
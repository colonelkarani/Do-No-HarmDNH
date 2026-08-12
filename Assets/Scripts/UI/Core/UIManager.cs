using UnityEngine;
using Unity.Cinemachine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private UINavigator navigator;
    [SerializeField] private CinemachineInputAxisController cameraInputController;

    [Header("Databases")]
    public HistoryQuestionDatabase globalHistoryDatabase;
    public ExaminationDatabase globalExamDatabase;
    public LabPanelDatabase globalLabPanelDatabase;
    public ImagingRequestDatabase globalImagingDatabase;

    public UINavigator Navigator => navigator;

    private void Awake()
    {
        navigator.OnClosed += () => SetHudInputEnabled(true);
    }

    public void OpenPatientActions(PatientController patient, PlayerController player)
    {
        navigator.SetContext(patient, player);
        var request = PatientActionFlow.BuildRequest(patient, player, navigator, this);
        navigator.Push(ScreenIds.PatientActions, request);
        SetHudInputEnabled(false);
    }

    public void OpenCupboard(Cupboard cupboard, PlayerController player)
    {
        navigator.SetContext(null, player); // no patient context - skips the proximity auto-close check, same as imaging
        var inventory = player.GetComponent<PlayerInventory>();
        var request = CupboardFlowBuilder.BuildRequest(cupboard, inventory, navigator);
        navigator.Push(ScreenIds.CupboardSelect, request);
        SetHudInputEnabled(false);
    }

    // Called by ImagingMachineInteract — not reached via Patient Actions.
    public void OpenImagingFlow(PatientController patient, ImagingModality modality)
    {
        navigator.SetContext(patient, null); // no PlayerController proximity check needed here;
                                              // ImagingMachineInteract already gated on the patient being present
        var request = ImagingFlowBuilder.BuildRegionRequest(patient, navigator, globalImagingDatabase, modality);
        navigator.Push(ScreenIds.ImagingRegionSelect, request);
        SetHudInputEnabled(false);
    }

    public void CloseUI()
    {
        navigator.CloseAll(); // this alone now triggers OnClosed → re-locks cursor
    }

    private void SetHudInputEnabled(bool enabled)
    {
        if (cameraInputController != null) cameraInputController.enabled = enabled;
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enabled;
    }

    private void Update()
    {
        if (!navigator.IsOpen) return;
        if (navigator.ContextPlayer == null) return; // imaging-console flow has no player-proximity context; skip
        if (navigator.ContextPatient == null) return;

        float sqrDist = (navigator.ContextPatient.transform.position - navigator.ContextPlayer.transform.position).sqrMagnitude;
        float radius = navigator.ContextPlayer.interactRadius;

        if (sqrDist > radius * radius)
            CloseUI();
    }
}
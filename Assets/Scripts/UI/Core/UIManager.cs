using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private UINavigator navigator;

    [Header("Databases")]
    public HistoryQuestionDatabase globalHistoryDatabase;
    public ExaminationDatabase globalExamDatabase;
    public LabPanelDatabase globalLabPanelDatabase;
    public ImagingRequestDatabase globalImagingDatabase;
    public InterventionDatabase globalInterventionDatabase;
    public DrugInteractionRuleDatabase globalInteractionDatabase;
    public BedsideTestDatabase globalBedsideTestDatabase;
    public SampleCollectionKitDatabase globalSampleKitDatabase;



    private PlayerBedsideResults bedsideResults;

    public UINavigator Navigator => navigator;

    private void Awake()
    {
        navigator.OnClosed += () => GameplayInputLock.Instance?.Release();
        var player = FindFirstObjectByType<PlayerController>();
        if (player != null)
            bedsideResults = player.GetComponent<PlayerBedsideResults>();
        else
            Debug.LogError("Player not found – bedside results will not work.");
    }

    public void OpenPatientActions(PatientController patient, PlayerController player)
    {
        navigator.SetContext(patient.transform, player);
        var request = PatientActionFlow.BuildRequest(patient, player, navigator, this);
        navigator.Push(ScreenIds.PatientActions, request);
        GameplayInputLock.Instance?.RequestUnlock();
    }

    public void OpenImagingFlow(PatientController patient, ImagingModality modality, Transform interactionSource, PlayerController player)
    {
        navigator.SetContext(interactionSource, player);   // ← now actually tracked
        var request = ImagingFlowBuilder.BuildRegionRequest(patient, navigator, globalImagingDatabase, modality);
        navigator.Push(ScreenIds.ImagingRegionSelect, request);
        GameplayInputLock.Instance?.RequestUnlock();
    }

public void OpenCupboard(Cupboard cupboard, PlayerController player)
{
    navigator.SetContext(cupboard.transform, player);   // ← now actually tracked
    var inventory = player.GetComponent<PlayerInventory>();
    var request = CupboardFlowBuilder.BuildRequest(cupboard, inventory, navigator);
    navigator.Push(ScreenIds.CupboardSelect, request);
    GameplayInputLock.Instance?.RequestUnlock();
}

public void OpenLabMachineFlow(LabMachineStation machine, SampleInstance sample, PlayerController player)
{
    navigator.SetContext(machine.transform, player);
    var request = LabMachineFlowBuilder.BuildRequest(machine, sample, navigator);
    navigator.Push(ScreenIds.LabMachineTestSelect, request);
    GameplayInputLock.Instance?.RequestUnlock();
}

    public void CloseUI()
    {
        navigator.CloseAll(); // triggers OnClosed -> GameplayInputLock.Release()
    }

    private void Update()
    {
        if (!navigator.IsOpen) return;
        if (navigator.ContextPlayer == null) return; // imaging / cupboard flows have no player-proximity context; skip
        if (navigator.ContextSource == null) return; // same for cupboard, which has no patient context at all

        float sqrDist = (navigator.ContextSource.position - navigator.ContextPlayer.transform.position).sqrMagnitude;
        float radius = navigator.ContextPlayer.interactRadius;
        if (sqrDist > radius * radius)
            CloseUI();
    }

    public PlayerBedsideResults BedsideResults => bedsideResults;
}
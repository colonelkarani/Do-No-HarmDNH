using UnityEngine;

public class UIManager : MonoBehaviour, IServiceConsumer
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

    public UINavigator Navigator => navigator;
    public IGameServices Services { get; private set; }

    // Was: player.GetComponent<PlayerBedsideResults>() off whichever
    // PlayerController FindFirstObjectByType() happened to return. Bedside
    // results now live in the session-scoped services, so there's nothing
    // to look up.
    public IPlayerBedsideResults BedsideResults => Services.BedsideResults;

    public void Inject(IGameServices services) => Services = services;

    private void Start()
    {
        navigator.OnClosed += () => Services.InputLock.Release();
    }

    public void OpenPatientActions(PatientController patient, PlayerController player)
    {
        navigator.SetContext(patient.transform, player);
        var request = PatientActionFlow.BuildRequest(patient, player, navigator, this, Services);
        navigator.Push(ScreenIds.PatientActions, request);
        Services.InputLock.RequestUnlock();
    }

    public void OpenImagingFlow(PatientController patient, ImagingModality modality, Transform interactionSource, PlayerController player)
    {
        navigator.SetContext(interactionSource, player);
        var request = ImagingFlowBuilder.BuildRegionRequest(patient, navigator, globalImagingDatabase, modality, Services);
        navigator.Push(ScreenIds.ImagingRegionSelect, request);
        Services.InputLock.RequestUnlock();
    }

    public void OpenCupboard(Cupboard cupboard, PlayerController player)
    {
        navigator.SetContext(cupboard.transform, player);
        var inventory = player.GetComponent<PlayerInventory>();
        var request = CupboardFlowBuilder.BuildRequest(cupboard, inventory, navigator);
        navigator.Push(ScreenIds.CupboardSelect, request);
        Services.InputLock.RequestUnlock();
    }

    public void OpenLabMachineFlow(LabMachineStation machine, SampleInstance sample, PlayerController player)
    {
        navigator.SetContext(machine.transform, player);
        var request = LabMachineFlowBuilder.BuildRequest(machine, sample, navigator, Services);
        navigator.Push(ScreenIds.LabMachineTestSelect, request);
        Services.InputLock.RequestUnlock();
    }

    public void CloseUI() => navigator.CloseAll();

    private void Update()
    {
        if (!navigator.IsOpen) return;
        if (navigator.ContextPlayer == null) return;
        if (navigator.ContextSource == null) return;
        float sqrDist = (navigator.ContextSource.position - navigator.ContextPlayer.transform.position).sqrMagnitude;
        float radius = navigator.ContextPlayer.interactRadius;
        if (sqrDist > radius * radius) CloseUI();
    }
}

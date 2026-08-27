// The single composition root. One instance per "session" - today that's
// the whole game, but nothing here assumes that: a server could build one
// GameServices per match/room and nothing in this class or its dependents
// would need to change.
public sealed class GameServices : IGameServices
{
    public IWarningPresenter Warnings { get; }
    public IProcessingIndicator Processing { get; }
    public IGameplayInputLock InputLock { get; }
    public IPatientExaminationService Examination { get; }
    public IImagingProcessor ImagingProcessor { get; }
    public IInterventionProcessor InterventionProcessor { get; }

    public IPlayerLabOrders LabOrders { get; }
    public IPlayerLabResults LabResults { get; }
    public IPlayerImagingResults ImagingResults { get; }
    public IPlayerInterventionHistory InterventionHistory { get; }
    public IPlayerTabletHistory TabletHistory { get; }
    public IPlayerTabletExam TabletExam { get; }
    public IPlayerBedsideResults BedsideResults { get; }

    public IMachineRegistry Machines { get; }
    public IStationRegistry Stations { get; }

    public IInterventionAdministrator InterventionAdministrator { get; }
    public ICaseLifecycle CaseLifecycle { get; }
    public IPatientDeathHandler DeathHandler { get; }
    public IPatientDischargeHandler DischargeHandler { get; }
    public IBedsideTestPerformer BedsidePerformer { get; }
    public ISafetyPreconditionChecker SafetyChecker { get; }
    public ILabSampleCollector SampleCollector { get; }
    public IPatientChartFormatter ChartFormatter { get; }

    public GameServices(
        IWarningPresenter warnings,
        IProcessingIndicator processing,
        IGameplayInputLock inputLock,
        IPatientExaminationService examination,
        IImagingProcessor imagingProcessor,
        IInterventionProcessor interventionProcessor)
    {
        Warnings = warnings;
        Processing = processing;
        InputLock = inputLock;
        Examination = examination;
        ImagingProcessor = imagingProcessor;
        InterventionProcessor = interventionProcessor;

        LabOrders = new PlayerLabOrders();
        LabResults = new PlayerLabResults();
        ImagingResults = new PlayerImagingResults();
        InterventionHistory = new PlayerInterventionHistory();
        TabletHistory = new PlayerTabletHistory();
        TabletExam = new PlayerTabletExam();
        BedsideResults = new PlayerBedsideResults();

        Machines = new MachineRegistry();
        Stations = new StationRegistry();

        SafetyChecker = new SafetyPreconditionChecker(LabResults, InterventionHistory);
        InterventionAdministrator = new InterventionAdministrator(Warnings, InterventionHistory, SafetyChecker);
        BedsidePerformer = new BedsideTestPerformer(Warnings);
        SampleCollector = new LabSampleCollector(Warnings);
        ChartFormatter = new PatientChartFormatter(TabletHistory, TabletExam, LabResults, ImagingResults);

        CaseLifecycle = new CaseLifecycle(LabOrders, InterventionHistory, LabResults, ImagingResults, TabletHistory, TabletExam, BedsideResults);
        DeathHandler = new PatientDeathHandler(Warnings, CaseLifecycle);
        DischargeHandler = new PatientDischargeHandler(Warnings, CaseLifecycle);
    }
}

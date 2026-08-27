public interface IGameServices
{
    // Scene-level presenters (own Unity lifecycle, wired by GameBootstrapper)
    IWarningPresenter Warnings { get; }
    IProcessingIndicator Processing { get; }
    IGameplayInputLock InputLock { get; }
    IPatientExaminationService Examination { get; }
    IImagingProcessor ImagingProcessor { get; }
    IInterventionProcessor InterventionProcessor { get; }

    // Per-session patient record stores (replace the old MonoBehaviour singletons)
    IPlayerLabOrders LabOrders { get; }
    IPlayerLabResults LabResults { get; }
    IPlayerImagingResults ImagingResults { get; }
    IPlayerInterventionHistory InterventionHistory { get; }
    IPlayerTabletHistory TabletHistory { get; }
    IPlayerTabletExam TabletExam { get; }
    IPlayerBedsideResults BedsideResults { get; }

    // Registries (replace the old static global lists)
    IMachineRegistry Machines { get; }
    IStationRegistry Stations { get; }

    // Workflow / rules objects (replace the old static utility classes)
    IInterventionAdministrator InterventionAdministrator { get; }
    ICaseLifecycle CaseLifecycle { get; }
    IPatientDeathHandler DeathHandler { get; }
    IPatientDischargeHandler DischargeHandler { get; }
    IBedsideTestPerformer BedsidePerformer { get; }
    ISafetyPreconditionChecker SafetyChecker { get; }
    ILabSampleCollector SampleCollector { get; }
    IPatientChartFormatter ChartFormatter { get; }
}

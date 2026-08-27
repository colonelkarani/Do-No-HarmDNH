using System.Collections.Generic;
using UnityEngine;

public class HospitalStation : MonoBehaviour, IServiceConsumer
{
    public StationType stationType;
    public string displayName;
    [SerializeField] private Transform stationPosition;
    [Header("Machine Docking")]
    [SerializeField] private List<MachineDockPoint> machineDockPoints = new List<MachineDockPoint>();

    public Vector3 TargetPosition;
    public PatientController occupyingPatient;
    public bool IsOccupied => occupyingPatient != null;
    public string DisplayName => string.IsNullOrEmpty(displayName) ? stationType.ToString() : displayName;

    private IStationRegistry _stations;
    private IPatientDischargeHandler _dischargeHandler;

    public void Inject(IGameServices services)
    {
        _stations = services.Stations;
        _dischargeHandler = services.DischargeHandler;
    }

    private void Awake()
    {
        TargetPosition = stationPosition != null ? stationPosition.position : transform.position;
    }

    // NOTE: was `static List<HospitalStation> all` + `OnEnable/OnDisable`.
    // Registration moved to Start() so it's guaranteed to run after
    // GameBootstrapper's injection pass (see PushableMachine for why).
    private void Start() => _stations?.Register(this);
    private void OnDestroy() => _stations?.Unregister(this);

    public bool TryReserve(PatientController patient)
    {
        if (occupyingPatient != null && occupyingPatient != patient) return false;
        occupyingPatient = patient;
        return true;
    }

    public void Release(PatientController patient)
    {
        if (occupyingPatient == patient) occupyingPatient = null;
    }

    public void CheckPatientArrived(PatientController patient)
    {
        patient.transform.rotation = transform.rotation;
        switch (stationType)
        {
            case StationType.Chair: patient.TransitionToState(patient.patientSittingState); break;
            case StationType.Bed: patient.TransitionToState(patient.patientSleepingState); break;
            case StationType.Billing: patient.TransitionToState(patient.patientIdleState); break;
            case StationType.ImagingBay: patient.TransitionToState(patient.patientIdleState); break;
            case StationType.WaitingRoom: patient.TransitionToState(patient.patientSittingState); break;
            case StationType.Discharge:
            case StationType.Surgery:
                _dischargeHandler.HandleDischarge(patient, stationType);
                break;
        }
    }

    public Transform GetDockAnchor(MachineType type)
    {
        var entry = machineDockPoints.Find(p => p.machineType == type);
        return entry?.dockAnchor;
    }
}

[System.Serializable]
public class MachineDockPoint
{
    public MachineType machineType;
    public Transform dockAnchor;
}

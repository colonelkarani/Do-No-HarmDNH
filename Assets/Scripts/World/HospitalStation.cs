using UnityEngine;
using System.Collections.Generic;

//First create the different stations  and their position
public class HospitalStation : MonoBehaviour
{

    private static readonly List<HospitalStation> all = new List<HospitalStation>();
    public static IReadOnlyList<HospitalStation> AllStations => all;
    
    public StationType stationType;
    public string displayName;
    [SerializeField] private Transform stationPosition;

     [Header("Machine Docking")]
    [Tooltip("Hand-placed spots where a pushable machine snaps to when docked here. One entry per machine type this station supports.")]
    [SerializeField] private List<MachineDockPoint> machineDockPoints = new List<MachineDockPoint>();

    public Vector3 TargetPosition ;

    public PatientController occupyingPatient;

    public bool IsOccupied => occupyingPatient!=null;
    public string DisplayName => string.IsNullOrEmpty(displayName) ? stationType.ToString() : displayName;
    private void Awake()
    {
        if (stationPosition!=null)
        {
            TargetPosition = stationPosition.position;
        }
        else
        {
            TargetPosition = transform.position;
        }
    }


    private void OnEnable() => all.Add(this);
    private void OnDisable() => all.Remove(this);

 public bool TryReserve(PatientController patient)
    {
        if (occupyingPatient != null && occupyingPatient != patient)
            return false; // someone else already has it
 
        occupyingPatient = patient;
        return true;
    }

     public void Release(PatientController patient)
    {
        if (occupyingPatient == patient)
            occupyingPatient = null;
    }

    public void CheckPatientArrived(PatientController Patient)
    {
        Patient.transform.rotation = transform.rotation;
        switch (stationType)
        {
            case StationType.Chair:
                Patient.TransitionToState(Patient.patientSittingState);
                break;
            case StationType.Bed:
                Patient.TransitionToState(Patient.patientSleepingState);
                break;
            case StationType.Billing:
                Patient.TransitionToState(Patient.patientIdleState);
                break;
            case StationType.ImagingBay:
                Patient.TransitionToState(Patient.patientIdleState);
                break;
            case StationType.WaitingRoom:
                Patient.TransitionToState(Patient.patientSittingState);
                break;
            case StationType.Discharge:
            case StationType.Surgery:
                PatientDischargeHandler.HandleDischarge(Patient, stationType);
                break;
        }
    }

       /// Returns the hand-placed dock anchor for the given machine type, or null if this
    /// station doesn't support docking that type of machine.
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
    [Tooltip("Empty GameObject positioned exactly where the machine should snap to when docked here.")]
    public Transform dockAnchor;
}


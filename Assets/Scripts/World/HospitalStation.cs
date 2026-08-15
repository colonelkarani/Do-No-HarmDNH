using UnityEngine;

//First create the different stations  and their position
public class HospitalStation : MonoBehaviour
{
    
    public StationType stationType;
    public string displayName;
    [SerializeField] private Transform stationPosition;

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

    public void CheckPatientArrived (PatientController Patient)
    {
        //First Align Transform
        Patient.transform.rotation = transform.rotation;

        switch(stationType)
        {
            case StationType.Chair:
                Debug.Log("I have reached the chair,I am sitting");
                Patient.TransitionToState(Patient.patientSittingState);
                break;
            case StationType.Bed:
                Debug.Log("I have reached the bed, I am sleeping");
                Patient.TransitionToState(Patient.patientSleepingState);
                break;
            case StationType.Billing:
                Debug.Log("I have reached the counter, I am paying");
                Patient.TransitionToState(Patient.patientIdleState);
                break;
            case StationType.ImagingBay:
                Debug.Log("I have reached the imaging bay, I am paying");
                Patient.TransitionToState(Patient.patientIdleState);
                break;
        }
    }
}


//Call a function when the patient is in that station


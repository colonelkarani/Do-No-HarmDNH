using UnityEngine;

public class PatientStateMachine
{

public IPatientState CurrentState{get; set;}
public PatientController PatientController;

//Called in the PatientControllerScript
public void Initialize(PatientController patientController, IPatientState startingState)
{
    PatientController = patientController;
    CurrentState = startingState;
    CurrentState.EnterState(this);
}
//Called In every patientState 
public void ChangeState(IPatientState newPatientState)
    {
        CurrentState?.ExitState(this);
        CurrentState = newPatientState;
        CurrentState.EnterState(this);
        Debug.Log($"Patient has entered {newPatientState} state");
    }

//For the states to access the update function
public void Tick()
{
    CurrentState?.UpdateState(this);

}

//For the states to access the fixedupdate function
public void FixedTick()
{
    CurrentState?.FixedUpdateState(this);
}

}

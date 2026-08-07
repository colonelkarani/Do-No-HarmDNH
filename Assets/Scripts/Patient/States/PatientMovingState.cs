public class PatientMovingState : IPatientState
{
    public void UpdateState(PatientStateMachine stateMachine)
    {
        var controller = stateMachine.PatientController;
        controller.UpdatePatientWalkSpeed();
       if(controller.CheckIfPatientStopped())
       {
            if(controller.station!=null)
            {
            HospitalStation station = controller.station;
            controller.station = null;
            controller.currentStation = station;
            station.CheckPatientArrived(controller);
            }
            else
            {
             stateMachine.ChangeState(controller.patientIdleState);
            }
       }
    }
    public void EnterState(PatientStateMachine stateMachine)
    {
        // var controller= stateMachine.PatientController;
        // controller.ApplyPatientMovement();
    }
    public void FixedUpdateState(PatientStateMachine stateMachine)
    {
       // var controller= stateMachine.PatientController;
        //controller.ApplyPatientMovement();
    }
    public void ExitState(PatientStateMachine stateMachine)
    {

    }
}

public class PatientMovingState : IPatientState
{
    public void UpdateState(PatientStateMachine stateMachine)
    {
        var controller = stateMachine.PatientController;
        controller.UpdatePatientWalkSpeed();
       if(controller.CheckIfPatientStopped()){stateMachine.ChangeState(controller.patientIdleState);};
    }
    public void EnterState(PatientStateMachine stateMachine)
    {
        var controller= stateMachine.PatientController;
        controller.ApplyPatientMovement();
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

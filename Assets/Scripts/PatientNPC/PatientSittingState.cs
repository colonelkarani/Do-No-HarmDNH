public class PatientSittingState : IPatientState
{
    public void EnterState(PatientStateMachine stateMachine)
    {
        var controller = stateMachine.PatientController;
        controller.SetPatientSitAnimation(true);
        controller.StopPatientHorizontalMovement();
    }
    public void UpdateState(PatientStateMachine stateMachine)
    {
    }
    public void FixedUpdateState(PatientStateMachine stateMachine)
    {
    }
    public void ExitState(PatientStateMachine stateMachine)
    {
         var controller = stateMachine.PatientController;
        controller.SetPatientSitAnimation(false);
        stateMachine.ChangeState(controller.patientMovingState);
    }
}

public class PatientSleepingState : IPatientState
{
    public void EnterState(PatientStateMachine stateMachine)
    {
        var controller = stateMachine.PatientController;
        controller.SetPatientSleepAnimation(true);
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
        controller.SetPatientSleepAnimation(false);
    }
}

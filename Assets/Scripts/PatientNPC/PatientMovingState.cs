public class PatientMovingState : IPatientState
{
    public void UpdateState(PatientStateMachine stateMachine)
    {

    }
    public void EnterState(PatientStateMachine stateMachine)
    {
        var controller= stateMachine.PatientController;
        controller.UpdatePatientWalkSpeed();
        if(controller.agent.velocity.sqrMagnitude<=0.01f){stateMachine.ChangeState(controller.patientIdleState);return;}
    }
    public void FixedUpdateState(PatientStateMachine stateMachine)
    {
        var controller= stateMachine.PatientController;
        controller.ApplyPatientMovement();
    }
    public void ExitState(PatientStateMachine stateMachine)
    {

    }
}

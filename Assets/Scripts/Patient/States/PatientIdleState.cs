public class PatientIdleState : IPatientState
{
    public void EnterState(PatientStateMachine stateMachine)
    {

    }
    public void UpdateState(PatientStateMachine stateMachine)
    {
        var controller= stateMachine.PatientController;
        controller.UpdatePatientWalkSpeed();
        if(controller.agent.velocity.sqrMagnitude>0.05f){stateMachine.ChangeState(controller.patientMovingState);return;}
        
    }
    public void FixedUpdateState(PatientStateMachine stateMachine)
    {
    }
    public void ExitState(PatientStateMachine stateMachine)
    {

    }
}

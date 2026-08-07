public class MovingState : IPlayerState
{
    public void EnterState(PlayerStateMachine stateMachine)
    {

    }
    public void UpdateState(PlayerStateMachine stateMachine)
    {
        var controller= stateMachine.PlayerController;
        controller.UpdateWalkSpeed();
        if(controller.InteractWasPressedThisFrame()){controller.PerformInteraction();}
        if(controller.SitWasPressedThisFrame()){stateMachine.ChangeState(controller.sittingState);return;}
        if(controller.ExamineWasPressedThisFrame()){stateMachine.ChangeState(controller.examiningPatientState);return;}
        if(controller.moveInput.sqrMagnitude<=0.01f){stateMachine.ChangeState(controller.idleState);return;}
    }
    public void FixedUpdateState(PlayerStateMachine stateMachine)
    {
        var controller= stateMachine.PlayerController;
        controller.ApplyMovement();
        controller.ApplyRotation();
        controller.ApplyJump();
    }
    public void ExitState(PlayerStateMachine stateMachine)
    {

    }
}

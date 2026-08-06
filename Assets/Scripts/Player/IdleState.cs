public class IdleState : IPlayerState
{
    public void EnterState(PlayerStateMachine stateMachine)
    {
stateMachine.PlayerController.StopHorizontalMovement();
    }
    public void UpdateState(PlayerStateMachine stateMachine)
    {
        var controller= stateMachine.PlayerController;
        controller.UpdateWalkSpeed();
        if(controller.InteractWasPressedThisFrame()){controller.PerformInteraction();}
        if(controller.SitWasPressedThisFrame()){stateMachine.ChangeState(controller.sittingState);return;}
        if(controller.ExamineWasPressedThisFrame()){stateMachine.ChangeState(controller.examiningPatientState);return;}
        if(controller.moveInput.sqrMagnitude>0.01f){stateMachine.ChangeState(controller.movingState);return;}
    }
    public void FixedUpdateState(PlayerStateMachine stateMachine)
    {
        var controller= stateMachine.PlayerController;
        //controller.ApplyMovement();
        controller.ApplyJump();
    }
    public void ExitState(PlayerStateMachine stateMachine)
    {

    }
}

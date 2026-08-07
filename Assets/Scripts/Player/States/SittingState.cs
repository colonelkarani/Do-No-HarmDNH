public class SittingState : IPlayerState
{
    public void EnterState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        controller.SetSitAnimation(true);
        controller.StopHorizontalMovement();
    }
    public void UpdateState(PlayerStateMachine stateMachine)
    {
        var controller= stateMachine.PlayerController;
        if(controller.SitWasPressedThisFrame()){stateMachine.ChangeState(controller.idleState);return;}
    }
    public void FixedUpdateState(PlayerStateMachine stateMachine)
    {
    }
    public void ExitState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        controller.SetSitAnimation(false);
    }
}

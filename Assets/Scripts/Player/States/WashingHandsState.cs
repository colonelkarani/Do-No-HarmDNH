public class WashingHandsState : IPlayerState
{
    public void EnterState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        controller.SetWashHandsAnimation(true);
        controller.StopHorizontalMovement();
    }
    public void UpdateState(PlayerStateMachine stateMachine)
    {
    }
    public void FixedUpdateState(PlayerStateMachine stateMachine)
    {
    }
    public void ExitState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        controller.SetWashHandsAnimation(false);
    }
}

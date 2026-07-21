 public interface IPlayerState
{
     void EnterState(PlayerStateMachine state);
     void ExitState(PlayerStateMachine state);
     void UpdateState(PlayerStateMachine state);
     void FixedUpdateState(PlayerStateMachine state);

}

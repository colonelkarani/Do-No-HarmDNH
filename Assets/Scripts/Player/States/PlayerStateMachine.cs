using UnityEngine;

public class PlayerStateMachine
{

public IPlayerState CurrentState{get; private set;}
public PlayerController PlayerController;

//Called in the PlayerControllerScript
public void Initialize(PlayerController playerController, IPlayerState startingState)
{
    PlayerController = playerController;
    CurrentState = startingState;
    CurrentState.EnterState(this);
}
//Called In every playerState 
public void ChangeState(IPlayerState newPlayerState)
    {
        CurrentState?.ExitState(this);
        CurrentState = newPlayerState;
        CurrentState.EnterState(this);
        Debug.Log($"Doctor has entered {newPlayerState} state");
    }

//For the states to access the update function
public void Tick()
{
    CurrentState?.UpdateState(this);

}

//For the states to access the fixedupdate function
public void FixedTick()
{
    CurrentState?.FixedUpdateState(this);
}

}

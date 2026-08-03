using UnityEngine;
using System.Collections.Generic;

public class UIStateMachine
{
    public IUIState CurrentState { get; private set; }
    public UIManager UIManager { get; private set; }

    private Stack<IUIState> history = new Stack<IUIState>();

    public UIStateMachine(UIManager uiManager, IUIState startingState)
    {
        UIManager = uiManager;
        CurrentState = startingState;
        CurrentState.EnterState(this);
    }

    // Forward navigation — pushes where we came FROM onto the stack
    public void ChangeState(IUIState newUIState)
    {
        CurrentState?.ExitState(this);
        history.Push(CurrentState);

        UIManager.HideAllPanels();
        CurrentState = newUIState;
        CurrentState.EnterState(this);
    }

    // Back navigation — pops the last state, does NOT push current onto history
    public void GoBack()
    {
        if (history.Count == 0) return;

        CurrentState?.ExitState(this);
        UIManager.HideAllPanels();

        CurrentState = history.Pop();
        CurrentState.EnterState(this);
    }

    // Full reset — e.g. an Escape key that bails out of a deep menu entirely
    public void GoToRoot(IUIState rootState)
    {
        CurrentState?.ExitState(this);
        history.Clear();
        UIManager.HideAllPanels();
        CurrentState = rootState;
        CurrentState.EnterState(this);
    }

    public void Tick() => CurrentState?.UpdateState(this);
}
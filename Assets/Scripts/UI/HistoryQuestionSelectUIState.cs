using System.Collections.Generic;

public class HistoryQuestionSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;

        if (manager.historyQuestionSelectPanel == null || manager.globalHistoryDatabase == null) return;

        // Fetch the questions for the chosen system
        List<HistoryQuestionTemplate> questionsForSystem = manager.globalHistoryDatabase.GetQuestionsBySystem(manager.contextSystem);

        manager.historyQuestionSelectPanel.SetActive(true);
        manager.historyQuestionSelectPanel.GetComponent<HistoryQuestionSelectUI>()
            ?.Show(manager.contextPatient, manager, manager.contextSystem, questionsForSystem);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}
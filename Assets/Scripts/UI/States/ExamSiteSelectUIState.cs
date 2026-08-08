using System.Collections.Generic;

public class ExamSiteSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.examSiteSelectPanel == null || manager.globalExamDatabase == null) return;

        List<ExaminationTemplate> sites = manager.globalExamDatabase
            .GetSitesBySystemAndType(manager.contextSystem, manager.contextExamType);

        manager.examSiteSelectPanel.SetActive(true);
        manager.examSiteSelectPanel.GetComponent<ExamSiteSelectUI>()
            ?.Show(manager.contextPatient, manager, manager.contextSystem, manager.contextExamType, sites);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}
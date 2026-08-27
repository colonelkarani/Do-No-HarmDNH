using System.Collections.Generic;

public interface IPlayerLabOrders
{
    bool WasOrderedThisStage(PatientController patient, LabPanelTemplate panel, int stageIndex);
    void MarkOrdered(PatientController patient, LabPanelTemplate panel, int stageIndex);
    void ClearForPatient(PatientController patient);
}

// Plain class now - no MonoBehaviour, no Awake() singleton guard, no static
// Instance. Constructed once by GameServices; anything that needs it gets
// the interface injected instead of reaching for a global.
public class PlayerLabOrders : IPlayerLabOrders
{
    private readonly HashSet<(PatientController patient, LabPanelTemplate panel, int stageIndex)> _orderedKeys = new();

    public bool WasOrderedThisStage(PatientController patient, LabPanelTemplate panel, int stageIndex) =>
        _orderedKeys.Contains((patient, panel, stageIndex));

    public void MarkOrdered(PatientController patient, LabPanelTemplate panel, int stageIndex) =>
        _orderedKeys.Add((patient, panel, stageIndex));

    public void ClearForPatient(PatientController patient) =>
        _orderedKeys.RemoveWhere(k => k.patient == patient);
}

using UnityEngine;
using System.Collections.Generic;

public class LabMachineStation : MonoBehaviour, IInteractable
{
    [Header("Machine Identity")]
    [Tooltip("Every panel THIS machine knows how to run. Multiple panels sharing the same required " +
             "sample source can all be run off one draw — e.g. a Chemistry Analyzer running CBC, U&E, and LFTs off one blood tube.")]
    public List<LabPanelTemplate> compatiblePanels = new List<LabPanelTemplate>();

    public UIManager uiManager;

    public void Interact(PlayerController player)
    {
        var inventory = player.GetComponent<PlayerInventory>();
        if (inventory == null) return;

        InventorySlot sampleSlot = FindCompatibleSample(inventory);
        if (sampleSlot == null)
        {
            WarningUI.Instance?.ShowWarning("No compatible sample to process here.");
            return;
        }

        SampleInstance sample = sampleSlot.worldObject.GetComponent<SampleInstance>();
        uiManager.OpenLabMachineFlow(this, sample, player);
    }

    public InventorySlot FindCompatibleSample(PlayerInventory inventory)
    {
        return inventory.items.Find(slot =>
        {
            var sample = slot.worldObject != null ? slot.worldObject.GetComponent<SampleInstance>() : null;
            return sample != null && compatiblePanels.Exists(p => p.requiredSampleSource == sample.sourceType);
        });
    }

    // Called by LabMachineFlowBuilder when the player picks a specific panel from the menu.
    public void RunPanel(SampleInstance sample, LabPanelTemplate panel)
    {
        PatientController patient = sample.sourcePatient;
        if (patient == null || patient.condition == null) return;

        int stageIndex = sample.stageIndexAtCollection;
        if (stageIndex < 0 || stageIndex >= patient.condition.stages.Count) return;

        PatientStage stage = patient.condition.stages[stageIndex];
        LabPanelResult authoredResult = stage.panelResults.Find(r => r.panelTemplate == panel);
        LabPanelResult finalResult = BuildFinalPanelResult(panel, authoredResult, patient.profile);

        PlayerLabResults.Instance?.AddResult(patient, finalResult);
        PlayerLabOrders.Instance?.MarkOrdered(patient, panel, stageIndex);
        WarningUI.Instance?.ShowWarning($"{panel.panelName} results ready.");
    }

    private LabPanelResult BuildFinalPanelResult(LabPanelTemplate panel, LabPanelResult authoredResult, PatientProfile profile)
    {
        // unchanged from your current implementation
        LabPanelResult finalResult = new LabPanelResult { panelTemplate = panel, componentResults = new List<ComponentResult>() };
        string sexRangeName = (profile != null) ? profile.sex.ToString() : null;
        foreach (LabTestTemplate componentTemplate in panel.includedComponents)
        {
            if (componentTemplate == null) continue;
            ComponentResult authoredComponent = authoredResult?.componentResults.Find(c => c.componentTemplate == componentTemplate);
            finalResult.componentResults.Add(authoredComponent ?? GenerateNormalComponentResult(componentTemplate, sexRangeName));
        }
        return finalResult;
    }

    private ComponentResult GenerateNormalComponentResult(LabTestTemplate componentTemplate, string sexRangeName)
    {
        // unchanged
        MinMaxRange range = !string.IsNullOrEmpty(sexRangeName) ? componentTemplate.GetRange(sexRangeName) : componentTemplate.defaultRange;
        float randomValue = Random.Range(range.Min, range.Max);
        return new ComponentResult { componentTemplate = componentTemplate, patientValue = randomValue.ToString("0.0"), isAbnormal = false, autoInterpretation = "" };
    }

    public string GetInteractPrompt(PlayerController player)
    {
        var inventory = player.GetComponent<PlayerInventory>();
        InventorySlot compatible = inventory != null ? FindCompatibleSample(inventory) : null;
        return compatible != null ? "Press E to run tests on this sample" : "No compatible sample";
    }
}
using UnityEngine;
using System.Collections.Generic;

public class LabMachineStation : MonoBehaviour, IInteractable
{
    [Header("Machine Identity")]
    [Tooltip("Which panels this specific machine can process (e.g. CBC Analyzer only takes the CBC panel)")]
    public List<LabPanelTemplate> compatiblePanels = new List<LabPanelTemplate>();

    [Header("Drop Settings")]
    public Transform dropPoint;


    public void Interact( PlayerController player)
    {

        InventorySlot sampleSlot = FindCompatibleSample(player);
        if (sampleSlot == null)
        {
            WarningUI.Instance?.ShowWarning("No compatible sample to process here.");
            return;
        }
        var playerInventory = player.GetComponent<PlayerInventory>();
        var playerIKDrop = player.GetComponent<PlayerIKDrop>();

        SampleInstance sample = sampleSlot.worldObject.GetComponent<SampleInstance>();
        GameObject sampleObj = playerInventory.RetrieveSpecificItem(sampleSlot);
        if (sampleObj == null) return;

          playerIKDrop.DropItem(sampleObj, dropPoint.position, dropPoint.rotation, true); // sample consumed into the machine
        ProcessSample(sample);
    }

    private InventorySlot FindCompatibleSample(PlayerController player)
    {
        var playerInventory = player.GetComponent<PlayerInventory>();
        
        return playerInventory.items.Find(slot =>
        {
            var sample = slot.worldObject != null ? slot.worldObject.GetComponent<SampleInstance>() : null;
            return sample != null && compatiblePanels.Contains(sample.targetPanel);
        });
    }

private void ProcessSample(SampleInstance sample)
{
    PatientController patient = sample.sourcePatient;
    if (patient == null || patient.condition == null) return;

    int stageIndex = sample.stageIndexAtCollection;
    if (stageIndex < 0 || stageIndex >= patient.condition.stages.Count) return;

    PatientStage stage = patient.condition.stages[stageIndex];
    LabPanelTemplate panel = sample.targetPanel;

    // Authored abnormal result for this panel, if any (may be entirely absent)
    LabPanelResult authoredResult = stage.panelResults.Find(r => r.panelTemplate == panel);

    LabPanelResult finalResult = BuildFinalPanelResult(panel, authoredResult, patient.profile);

    PlayerLabResults.Instance?.AddResult(patient, finalResult);
    WarningUI.Instance?.ShowWarning($"{panel.panelName} results ready.");
}

private LabPanelResult BuildFinalPanelResult(LabPanelTemplate panel, LabPanelResult authoredResult, PatientProfile profile)
{
    LabPanelResult finalResult = new LabPanelResult
    {
        panelTemplate = panel,
        componentResults = new List<ComponentResult>()
    };

    string sexRangeName = (profile != null) ? profile.sex.ToString() : null; // "Male" / "Female"

    foreach (LabTestTemplate componentTemplate in panel.includedComponents)
    {
        if (componentTemplate == null) continue;

        // Was this component explicitly authored (i.e. it's the abnormal finding)?
        ComponentResult authoredComponent = authoredResult?.componentResults.Find(c => c.componentTemplate == componentTemplate);

        if (authoredComponent != null)
        {
            finalResult.componentResults.Add(authoredComponent);
        }
        else
        {
            finalResult.componentResults.Add(GenerateNormalComponentResult(componentTemplate, sexRangeName));
        }
    }

    return finalResult;
}

private ComponentResult GenerateNormalComponentResult(LabTestTemplate componentTemplate, string sexRangeName)
{
    MinMaxRange range = !string.IsNullOrEmpty(sexRangeName)
        ? componentTemplate.GetRange(sexRangeName)
        : componentTemplate.defaultRange;

    float randomValue = Random.Range(range.Min, range.Max);

    return new ComponentResult
    {
        componentTemplate = componentTemplate,
        patientValue = randomValue.ToString("0.0"),
        isAbnormal = false,
        autoInterpretation = ""
    };
}

    public string GetInteractPrompt(PlayerController player)
    {
        var playerInventory = player.GetComponent<PlayerInventory>();

        InventorySlot compatible = playerInventory != null ? FindCompatibleSample(player) : null;
        return compatible != null ? "Press E to process sample" : "No compatible sample";
    }
}
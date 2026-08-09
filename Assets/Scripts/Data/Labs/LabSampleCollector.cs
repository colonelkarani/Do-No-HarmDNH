using UnityEngine;

public static class LabSampleCollector
{
    public static bool TryCollectSample(PatientController patient, LabPanelTemplate panel, PlayerInventory inventory)
    {
        var checkResult = KitRequirementChecker.Check(panel.requiredKitItems, inventory);

        if (!checkResult.canProceed)
        {
            if (WarningUI.Instance != null)
                WarningUI.Instance.ShowWarning("Missing required item to collect this sample.");
            return false;
        }

        var containerReq = panel.requiredKitItems.Find(k => k.isSampleContainer);
        if (containerReq.item == null)
        {
            Debug.LogError($"{panel.panelName} has no item marked as isSampleContainer!");
            return false;
        }

        InventorySlot tubeSlot = inventory.items.Find(s => s.data == containerReq.item);
        if (tubeSlot == null) return false;

        SampleInstance sample = tubeSlot.worldObject.AddComponent<SampleInstance>();
        sample.sourceType = panel.requiredSampleSource;
        sample.targetPanel = panel;
        sample.sourcePatient = patient;
        sample.stageIndexAtCollection = patient.currentStageIndex;
        sample.currentState = SampleState.Collected;

        PlayerLabOrders.Instance?.MarkOrdered(patient, panel);
        inventory.NotifyInventoryChanged();
        return true;
    }
}
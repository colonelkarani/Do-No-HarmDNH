using UnityEngine;

public static class LabSampleCollector
{
    public static bool TryCollectSample(PatientController patient, SampleCollectionKit kit, PlayerInventory inventory)
    {
        var checkResult = KitRequirementChecker.Check(kit.requiredKitItems, inventory);
        if (!checkResult.canProceed)
        {
            WarningUI.Instance?.ShowWarning("Missing required item to collect this sample.");
            return false;
        }

        var containerReq = kit.requiredKitItems.Find(k => k.isSampleContainer);
        if (containerReq.item == null)
        {
            Debug.LogError($"{kit.name} has no item marked as isSampleContainer!");
            return false;
        }

        InventorySlot tubeSlot = inventory.items.Find(s => s.data == containerReq.item);
        if (tubeSlot == null) return false;

        SampleInstance sample = tubeSlot.worldObject.AddComponent<SampleInstance>();
        sample.sourceType = kit.sourceType;
        sample.targetPanel = null;                      // decided later, at the machine
        sample.sourcePatient = patient;
        sample.stageIndexAtCollection = patient.currentStageIndex;
        sample.currentState = SampleState.Collected;

        bool sterileBreach = checkResult.hasSafetyIssue;
        foreach (var req in kit.requiredKitItems)
        {
            if (req.isSampleContainer) continue;
            InventorySlot usedSlot = inventory.items.Find(s => s.data == req.item && s.currentState == ItemState.Unused);
            if (usedSlot == null) continue;
            usedSlot.currentState = (sterileBreach && usedSlot.data.requiresSterility)
                ? ItemState.Contaminated
                : ItemState.Used;
        }

        if (sterileBreach)
            WarningUI.Instance?.ShowWarning("Sample taken without proper sterile technique!");

        inventory.NotifyInventoryChanged();
        return true;   // note: no PlayerLabOrders.MarkOrdered here anymore — that's per-panel, decided at the machine
    }
}
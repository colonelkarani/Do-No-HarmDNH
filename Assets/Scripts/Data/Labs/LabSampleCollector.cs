using UnityEngine;

public static class LabSampleCollector
{
    public static bool TryCollectSample(PatientController patient, SampleCollectionKit kit, PlayerInventory inventory)
    {
        var containerSlots = inventory.items.FindAll(s => kit.validContainers.Contains(s.data));
        if (containerSlots.Count == 0)
        {
            WarningUI.Instance?.ShowWarning($"Need a container for {kit.sourceType} (e.g. an EDTA or Heparin tube).");
            return false;
        }

        var checkResult = KitRequirementChecker.Check(kit.sharedRequirements, inventory);
        if (!checkResult.canProceed)
        {
            WarningUI.Instance?.ShowWarning("Missing required item to collect this sample.");
            return false;
        }

        // Fill every held container in one draw.
        foreach (var tubeSlot in containerSlots)
        {
            SampleInstance sample = tubeSlot.worldObject.AddComponent<SampleInstance>();
            sample.sourceType = kit.sourceType;
            sample.targetPanel = null;
            sample.sourcePatient = patient;
            sample.stageIndexAtCollection = patient.currentStageIndex;
            sample.currentState = SampleState.Collected;
        }

        // Shared consumables are used ONCE per draw, not once per tube.
        bool sterileBreach = checkResult.hasSafetyIssue;
        foreach (var req in kit.sharedRequirements)
        {
            var slot = inventory.items.Find(s => s.data == req.item && s.currentState == ItemState.Unused);
            if (slot == null) continue;
            slot.currentState = (sterileBreach && slot.data.requiresSterility)
                ? ItemState.Contaminated
                : ItemState.Used;
        }

        if (sterileBreach)
            WarningUI.Instance?.ShowWarning("Sample taken without proper sterile technique!");

        WarningUI.Instance?.ShowWarning(
            $"Collected {containerSlots.Count} sample{(containerSlots.Count > 1 ? "s" : "")} for {kit.sourceType}.");
        inventory.NotifyInventoryChanged();
        return true;
    }
}
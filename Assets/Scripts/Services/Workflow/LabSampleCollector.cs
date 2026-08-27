public interface ILabSampleCollector
{
    bool TryCollectSample(PatientController patient, SampleCollectionKit kit, PlayerInventory inventory);
}

public class LabSampleCollector : ILabSampleCollector
{
    private readonly IWarningPresenter _warnings;

    public LabSampleCollector(IWarningPresenter warnings)
    {
        _warnings = warnings;
    }

    public bool TryCollectSample(PatientController patient, SampleCollectionKit kit, PlayerInventory inventory)
    {
        var containerSlots = inventory.items.FindAll(s => kit.validContainers.Contains(s.data));
        if (containerSlots.Count == 0)
        {
            _warnings.ShowWarning($"Need a container for {kit.sourceType} (e.g. an EDTA or Heparin tube).");
            return false;
        }
        var checkResult = KitRequirementChecker.Check(kit.sharedRequirements, inventory);
        if (!checkResult.canProceed)
        {
            _warnings.ShowWarning("Missing required item to collect this sample.");
            return false;
        }
        foreach (var tubeSlot in containerSlots)
        {
            SampleInstance sample = tubeSlot.worldObject.AddComponent<SampleInstance>();
            sample.sourceType = kit.sourceType;
            sample.targetPanel = null;
            sample.sourcePatient = patient;
            sample.stageIndexAtCollection = patient.currentStageIndex;
            sample.currentState = SampleState.Collected;
        }
        bool sterileBreach = checkResult.hasSafetyIssue;
        foreach (var req in kit.sharedRequirements)
        {
            var slot = inventory.items.Find(s => s.data == req.item && s.currentState == ItemState.Unused);
            if (slot == null) continue;
            slot.currentState = (sterileBreach && slot.data.requiresSterility) ? ItemState.Contaminated : ItemState.Used;
        }
        if (sterileBreach) _warnings.ShowWarning("Sample taken without proper sterile technique!");
        _warnings.ShowWarning($"Collected {containerSlots.Count} sample{(containerSlots.Count > 1 ? "s" : "")} for {kit.sourceType}.");
        inventory.NotifyInventoryChanged();
        return true;
    }
}

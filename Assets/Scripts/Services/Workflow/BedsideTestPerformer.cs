using UnityEngine;

public interface IBedsideTestPerformer
{
    void PerformTest(PatientController patient, BedsideTestData test, PlayerInventory inventory, IPlayerBedsideResults resultStore, IMachineRegistry machines);
}

public class BedsideTestPerformer : IBedsideTestPerformer
{
    private readonly IWarningPresenter _warnings;

    public BedsideTestPerformer(IWarningPresenter warnings)
    {
        _warnings = warnings;
    }

    public void PerformTest(PatientController patient, BedsideTestData test, PlayerInventory inventory, IPlayerBedsideResults resultStore, IMachineRegistry machines)
    {
        if (test.requiresDockedMachine)
        {
            var machine = machines.FindDockedAt(patient.currentStation, test.requiredMachineType);
            if (machine == null)
            {
                _warnings.ShowWarning($"Bring the {test.requiredMachineType} machine to the bedside first.");
                return;
            }
        }
        else if (test.primaryItem != null)
        {
            bool hasPrimary = inventory.items.Exists(s => s.data == test.primaryItem);
            if (!hasPrimary)
            {
                _warnings.ShowWarning($"Need {test.primaryItem.itemName}.");
                return;
            }
        }

        var kitCheck = KitRequirementChecker.Check(test.consumableKitRequirements, inventory);
        if (!kitCheck.canProceed)
        {
            _warnings.ShowWarning("Missing consumables for this test.");
            return;
        }

        PatientStage stage = patient.CurrentStage;
        BedsideTestResult authored = stage?.authoredBedsideResults?.Find(r => r.test == test);

        if (test.IsPanel) PerformPanelTest(patient, test, stage, authored, resultStore);
        else PerformSingleValueTest(patient, test, stage, authored, resultStore);

        foreach (var req in test.consumableKitRequirements)
        {
            var slot = inventory.items.Find(s => s.data == req.item && s.currentState == ItemState.Unused);
            if (slot != null) slot.currentState = ItemState.Used;
        }
        if (test.destroysPrimaryItem && test.primaryItem != null)
        {
            var primarySlot = inventory.items.Find(s => s.data == test.primaryItem);
            if (primarySlot != null) inventory.DestroySpecificItem(primarySlot);
        }
        inventory.NotifyInventoryChanged();
        _warnings.ShowWarning($"{test.testName} results out. Press tab to view");
    }

    private void PerformSingleValueTest(PatientController patient, BedsideTestData test, PatientStage stage, BedsideTestResult authored, IPlayerBedsideResults resultStore)
    {
        string resultValue;
        bool isAbnormal;
        Sprite resultImage = null;
        string clinicalNote = "";

        if (authored != null)
        {
            resultValue = authored.patientValue;
            isAbnormal = authored.isAbnormal;
            clinicalNote = authored.clinicalNote;
            if (authored.resultImage != null) resultImage = authored.resultImage;
            else if (!authored.isAbnormal) resultImage = PickFallbackImage(test);
            else if (test.hasImageResult)
                Debug.LogWarning($"[Bedside] {test.testName} authored as abnormal at stage {patient.currentStageIndex} but has no resultImage assigned.");
        }
        else
        {
            string rangeKey = stage?.bedsideNormalRangeKey ?? "Random";
            BedsideNormalRange range = test.GetRange(rangeKey);
            float min = range.normalMin, max = range.normalMax;
            float rawValue = Random.Range(min, max);
            isAbnormal = Random.value < 0.3f;
            if (isAbnormal)
                rawValue = Random.value < 0.5f ? max * Random.Range(1.1f, 1.8f) : min * Random.Range(0.5f, 0.9f);
            rawValue = Mathf.Clamp(rawValue, min * 0.3f, max * 2.5f);
            resultValue = $"{rawValue:F1}";
            if (test.hasImageResult)
            {
                resultImage = PickFallbackImage(test);
                clinicalNote = test.normalFallbackReportText;
            }
        }
        resultStore?.AddResult(patient, test, resultValue, isAbnormal, resultImage, clinicalNote);
    }

    private void PerformPanelTest(PatientController patient, BedsideTestData test, PatientStage stage, BedsideTestResult authored, IPlayerBedsideResults resultStore)
    {
        System.Collections.Generic.List<BedsideComponentResult> componentResults;
        if (authored != null && authored.componentResults != null && authored.componentResults.Count > 0)
        {
            componentResults = authored.componentResults;
        }
        else
        {
            string rangeKey = stage?.bedsideNormalRangeKey ?? "Random";
            componentResults = new System.Collections.Generic.List<BedsideComponentResult>();
            foreach (var component in test.components)
            {
                BedsideNormalRange range = component.GetRange(rangeKey);
                float min = range.normalMin, max = range.normalMax;
                float rawValue = Random.Range(min, max);
                bool abnormal = Random.value < 0.3f;
                if (abnormal)
                    rawValue = Random.value < 0.5f ? max * Random.Range(1.1f, 1.8f) : min * Random.Range(0.5f, 0.9f);
                rawValue = Mathf.Clamp(rawValue, min * 0.3f, max * 2.5f);
                componentResults.Add(new BedsideComponentResult
                {
                    componentTemplate = component,
                    patientValue = $"{rawValue:F1}",
                    isAbnormal = abnormal
                });
            }
        }
        resultStore?.AddPanelResult(patient, test, componentResults);
    }

    private static Sprite PickFallbackImage(BedsideTestData test)
    {
        if (test.normalFallbackImages == null || test.normalFallbackImages.Count == 0) return null;
        return test.normalFallbackImages[Random.Range(0, test.normalFallbackImages.Count)];
    }
}

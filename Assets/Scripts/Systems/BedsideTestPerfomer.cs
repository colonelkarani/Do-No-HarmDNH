using UnityEngine;

public static class BedsideTestPerformer
{
    public static void PerformTest(
        PatientController patient,
        BedsideTestData test,
        PlayerInventory inventory,
        PlayerBedsideResults resultStore)
    {
        if (test.requiresDockedMachine)
        {
            var machine = MachineRegistry.FindDockedAt(patient.currentStation, test.requiredMachineType);
            if (machine == null)
            {
                WarningUI.Instance?.ShowWarning($"Bring the {test.requiredMachineType} machine to the bedside first.");
                return;
            }
        }
        else if (test.primaryItem != null)
        {
            bool hasPrimary = inventory.items.Exists(s => s.data == test.primaryItem);
            if (!hasPrimary)
            {
                WarningUI.Instance?.ShowWarning($"Need {test.primaryItem.itemName}.");
                return;
            }
        }

        var kitCheck = KitRequirementChecker.Check(test.consumableKitRequirements, inventory);
        if (!kitCheck.canProceed)
        {
            WarningUI.Instance?.ShowWarning("Missing consumables for this test.");
            return;
        }

        PatientStage stage = patient.CurrentStage;
        BedsideTestResult authored = stage?.authoredBedsideResults?.Find(r => r.test == test);

        if (test.IsPanel)
        {
            PerformPanelTest(patient, test, stage, authored, resultStore);
        }
        else
        {
            PerformSingleValueTest(patient, test, stage, authored, resultStore);
        }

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

        WarningUI.Instance?.ShowWarning($"{test.testName} results out. Press tab to view");
    }

    private static void PerformSingleValueTest(
        PatientController patient, BedsideTestData test, PatientStage stage,
        BedsideTestResult authored, PlayerBedsideResults resultStore)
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
            // Only borrow from the "normal" fallback pool if this authored result is itself
            // normal but just didn't attach a specific image. Never substitute a normal-looking
            // fallback image for an authored ABNORMAL result missing its own image — that would
            // silently show a healthy trace for a sick patient. Log a warning instead so it gets caught.
            if (authored.resultImage != null)
                resultImage = authored.resultImage;
            else if (!authored.isAbnormal)
                resultImage = PickFallbackImage(test);
            else if (test.hasImageResult)
                Debug.LogWarning($"[Bedside] {test.testName} authored as abnormal at stage {patient.currentStageIndex} but has no resultImage assigned.");
            Debug.Log($"[Bedside] Authored: {test.testName} = {resultValue} (Stage {patient.currentStageIndex})");
        }
        else
        {
            string rangeKey = stage?.bedsideNormalRangeKey ?? "Random";
            BedsideNormalRange range = test.GetRange(rangeKey);
            float min = range.normalMin;
            float max = range.normalMax;

            float rawValue = Random.Range(min, max);
            isAbnormal = Random.value < 0.3f; // 30% chance of abnormality
            if (isAbnormal)
            {
                rawValue = Random.value < 0.5f
                    ? max * Random.Range(1.1f, 1.8f)
                    : min * Random.Range(0.5f, 0.9f);
            }
            rawValue = Mathf.Clamp(rawValue, min * 0.3f, max * 2.5f);
            resultValue = $"{rawValue:F1}";

            // Non-authored tests only get a fallback image if the test is flagged as image-bearing
            // (e.g. ECG always shows a trace) — a random thermometer reading never needs a picture.
            if (test.hasImageResult)
            {
                resultImage = PickFallbackImage(test);
                clinicalNote = test.normalFallbackReportText;
            }

            Debug.Log($"[Bedside] Random ({rangeKey}): {test.testName} = {resultValue} (Range: {min}-{max})");
        }

        resultStore?.AddResult(patient, test, resultValue, isAbnormal, resultImage, clinicalNote);
    }

    private static void PerformPanelTest(
        PatientController patient, BedsideTestData test, PatientStage stage,
        BedsideTestResult authored, PlayerBedsideResults resultStore)
    {
        System.Collections.Generic.List<BedsideComponentResult> componentResults;

        if (authored != null && authored.componentResults != null && authored.componentResults.Count > 0)
        {
            componentResults = authored.componentResults;
            Debug.Log($"[Bedside] Authored panel: {test.testName} ({componentResults.Count} components, Stage {patient.currentStageIndex})");
        }
        else
        {
            if (authored != null)
                Debug.LogWarning($"[Bedside] {test.testName} is a panel test but authored result has no componentResults — falling back to random values.");

            string rangeKey = stage?.bedsideNormalRangeKey ?? "Random";
            componentResults = new System.Collections.Generic.List<BedsideComponentResult>();

            foreach (var component in test.components)
            {
                BedsideNormalRange range = component.GetRange(rangeKey);
                float min = range.normalMin;
                float max = range.normalMax;
                float rawValue = Random.Range(min, max);
                bool abnormal = Random.value < 0.3f;
                if (abnormal)
                    rawValue = Random.value < 0.5f ? max * Random.Range(1.1f, 1.8f) : min * Random.Range(0.5f, 0.9f);
                rawValue = Mathf.Clamp(rawValue, min * 0.3f, max * 2.5f);

                componentResults.Add(new BedsideComponentResult
                {
                    componentTemplate = component,   // ← reference, not a typed name
                    patientValue = $"{rawValue:F1}",
                    isAbnormal = abnormal
                });
            }

            Debug.Log($"[Bedside] Random panel ({rangeKey}): {test.testName} — {componentResults.Count} components generated");
        }

        resultStore?.AddPanelResult(patient, test, componentResults);
    }

    private static Sprite PickFallbackImage(BedsideTestData test)
    {
        if (test.normalFallbackImages == null || test.normalFallbackImages.Count == 0) return null;
        return test.normalFallbackImages[Random.Range(0, test.normalFallbackImages.Count)];
    }
}
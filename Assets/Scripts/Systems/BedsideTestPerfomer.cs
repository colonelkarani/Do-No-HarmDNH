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

        string resultValue;
        bool isAbnormal = false;
        Sprite resultImage = null;
        string clinicalNote = "";

        PatientStage stage = patient.CurrentStage;
        BedsideTestResult authored = stage?.authoredBedsideResults?.Find(r => r.test == test);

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

        resultStore?.AddResult(patient, test, resultValue, isAbnormal, resultImage, clinicalNote);
        inventory.NotifyInventoryChanged();

        string flag = isAbnormal ? " ⚠" : "";
        WarningUI.Instance?.ShowWarning($"{test.testName}: {resultValue} {test.units}{flag}");
    }

    private static Sprite PickFallbackImage(BedsideTestData test)
    {
        if (test.normalFallbackImages == null || test.normalFallbackImages.Count == 0) return null;
        return test.normalFallbackImages[Random.Range(0, test.normalFallbackImages.Count)];
    }
}
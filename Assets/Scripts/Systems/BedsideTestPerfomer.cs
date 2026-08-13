using UnityEngine;

public static class BedsideTestPerformer
{
    public static void PerformTest(
        PatientController patient,
        BedsideTestData test,
        PlayerInventory inventory,
        PlayerBedsideResults resultStore)
    {
        // 1. Check primary item
        if (test.primaryItem != null)
        {
            bool hasPrimary = inventory.items.Exists(s => s.data == test.primaryItem);
            if (!hasPrimary)
            {
                WarningUI.Instance?.ShowWarning($"Need {test.primaryItem.itemName}.");
                return;
            }
        }

        // 2. Check consumables
        var kitCheck = KitRequirementChecker.Check(test.consumableKitRequirements, inventory);
        if (!kitCheck.canProceed)
        {
            WarningUI.Instance?.ShowWarning("Missing consumables for this test.");
            return;
        }

        // 3. ---- RESOLVE THE RESULT (2-Layer: Authored vs Random) ----
        string resultValue;
        bool isAbnormal = false;

        // --- LAYER 1: Authored (Stage-Specific) ---
        PatientStage stage = patient.CurrentStage;
        BedsideTestResult authored = stage?.authoredBedsideResults?.Find(r => r.test == test);

        if (authored != null)
        {
            // Use the exact authored value
            resultValue = authored.patientValue;
            isAbnormal = authored.isAbnormal;
            Debug.Log($"[Bedside] Authored: {test.testName} = {resultValue} (Stage {patient.currentStageIndex})");
        }
        else
        {
            // --- LAYER 2: Random Generation using the NAMED RANGE from the Stage ---
            // Read the range key from the current stage
            string rangeKey = stage?.bedsideNormalRangeKey ?? "Random";
            BedsideNormalRange range = test.GetRange(rangeKey);

            float min = range.normalMin;
            float max = range.normalMax;

            // Generate the random value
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
            Debug.Log($"[Bedside] Random ({rangeKey}): {test.testName} = {resultValue} (Range: {min}-{max})");
        }

        // 4. Consume items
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

        // 5. Save the result
        resultStore?.AddResult(patient, test, resultValue, isAbnormal);
        inventory.NotifyInventoryChanged();

        // 6. Show feedback
        string flag = isAbnormal ? " ⚠" : "";
        WarningUI.Instance?.ShowWarning($"{test.testName}: {resultValue} {test.units}{flag}");
    }
}
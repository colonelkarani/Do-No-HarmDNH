using UnityEngine;

public static class BedsideTestPerformer
{
    public static void PerformTest(
        PatientController patient,
        BedsideTestData test,
        PlayerInventory inventory,
        PlayerBedsideResults resultStore)
    {
        if (test.primaryItem != null)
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

        PatientStage stage = patient.CurrentStage;
        BedsideTestResult authored = stage?.authoredBedsideResults?.Find(r => r.test == test);

        if (authored != null)
        {
            resultValue = authored.patientValue;
            isAbnormal = authored.isAbnormal;
            Debug.Log($"[Bedside] Authored: {test.testName} = {resultValue} (Stage {patient.currentStageIndex})");
        }
        else
        {
            string rangeKey = stage?.bedsideNormalRangeKey ?? "Random";
            BedsideNormalRange range = test.GetRange(rangeKey);
            float min = range.normalMin;
            float max = range.normalMax;

            float rawValue = Random.Range(min, max);
            isAbnormal = Random.value < 0.3f;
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

        // If a SafetyRequired consumable (e.g. gloves) was missing, sterile items used here are contaminated.
        bool sterileBreach = kitCheck.hasSafetyIssue;

        foreach (var req in test.consumableKitRequirements)
        {
            var slot = inventory.items.Find(s => s.data == req.item && s.currentState == ItemState.Unused);
            if (slot == null) continue;

            slot.currentState = (sterileBreach && slot.data.requiresSterility)
                ? ItemState.Contaminated
                : ItemState.Used;
        }

        if (test.destroysPrimaryItem && test.primaryItem != null)
        {
            var primarySlot = inventory.items.Find(s => s.data == test.primaryItem);
            if (primarySlot != null)
            {
                if (primarySlot.data.usageType == ItemUsageType.SingleUse)
                {
                    // Stays in the pocket, visibly used/contaminated, until the player disposes of it.
                    primarySlot.currentState = (sterileBreach && primarySlot.data.requiresSterility)
                        ? ItemState.Contaminated
                        : ItemState.Used;
                }
                else
                {
                    inventory.DestroySpecificItem(primarySlot);
                }
            }
        }

        if (sterileBreach)
            WarningUI.Instance?.ShowWarning("Test performed without proper sterile technique!");

        resultStore?.AddResult(patient, test, resultValue, isAbnormal);
        inventory.NotifyInventoryChanged();

        string flag = isAbnormal ? " ⚠" : "";
        WarningUI.Instance?.ShowWarning($"{test.testName}: {resultValue} {test.units}{flag}");
    }
}
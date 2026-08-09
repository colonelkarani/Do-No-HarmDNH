using System.Collections.Generic;

public static class KitRequirementChecker
{
    public struct KitCheckResult
    {
        public bool canProceed;
        public List<ItemData> missingRequired;
        public bool hasSafetyIssue;
    }

    public static KitCheckResult Check(List<KitRequirement> requirements, PlayerInventory inventory)
    {
        var result = new KitCheckResult { missingRequired = new List<ItemData>(), canProceed = true };

        foreach (var req in requirements)
        {
            bool hasItem = inventory.items.Exists(slot => slot.data == req.item);

            if (!hasItem)
            {
                if (req.requirementType == KitRequirementType.RequiredToProceed)
                {
                    result.canProceed = false;
                    result.missingRequired.Add(req.item);
                }
                else if (req.requirementType == KitRequirementType.SafetyRequired)
                {
                    result.hasSafetyIssue = true;
                }
            }
        }
        return result;
    }
}
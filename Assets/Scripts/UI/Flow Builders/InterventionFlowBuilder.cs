using System.Collections.Generic;
using System;

public static class InterventionFlowBuilder
{
    public static ListScreenRequest BuildGroupRequest(
        PatientController patient, PlayerInventory inventory,
        InterventionDatabase interventionDb, DrugInteractionRuleDatabase interactionDb, UINavigator nav)
    {
        var options = new List<ListOption>();
        foreach (InterventionGroup group in Enum.GetValues(typeof(InterventionGroup)))
        {
            InterventionGroup captured = group;
            options.Add(new ListOption
            {
                Label = InterventionCategoryGroups.DisplayName(captured),
                OnSelected = () => nav.Push(ScreenIds.InterventionListSelect,
                    BuildListRequest(patient, inventory, interventionDb, interactionDb, nav, captured))
            });
        }
        return new ListScreenRequest { Title = $"Interventions for {patient.name}", Options = options };
    }

    private static ListScreenRequest BuildListRequest(
        PatientController patient, PlayerInventory inventory,
        InterventionDatabase interventionDb, DrugInteractionRuleDatabase interactionDb, UINavigator nav,
        InterventionGroup group)
    {
        var matching = interventionDb.allInterventions
            .FindAll(i => i != null && InterventionCategoryGroups.GetGroup(i.category) == group);

        var options = new List<ListOption>();
        foreach (var intervention in matching)
        {
            InterventionData captured = intervention;

            if (captured.requiresPrimaryItem)
            {
                bool holdingItem = inventory.items.Exists(s => s.data == captured.primaryItem);
                var kitCheck = KitRequirementChecker.Check(captured.proceduralKitRequirements, inventory);
                bool canProceed = holdingItem && kitCheck.canProceed;

                options.Add(new ListOption
                {
                    Label = BuildLabel(captured, holdingItem, kitCheck.canProceed),
                    Interactable = canProceed,
                    OnSelected = () =>
                    {
                        InterventionProcessor.Instance.Perform(patient, captured, inventory, interactionDb);
                        nav.CloseAll();
                    }
                });
            }
            else
            {
                // Always available (Counselling, Administrative, Handoff, item-free Life Support) —
                // still respects proceduralKitRequirements if the asset happens to define any.
                var kitCheck = KitRequirementChecker.Check(captured.proceduralKitRequirements, inventory);
                options.Add(new ListOption
                {
                    Label = kitCheck.canProceed ? captured.interventionName : $"{captured.interventionName} (missing kit)",
                    Interactable = kitCheck.canProceed,
                    OnSelected = () =>
                    {
                        InterventionProcessor.Instance.Perform(patient, captured, inventory, interactionDb);
                        nav.CloseAll();
                    }
                });
            }
        }

        if (options.Count == 0)
            options.Add(new ListOption { Label = "Nothing available in this category.", Interactable = false });

        return new ListScreenRequest { Title = InterventionCategoryGroups.DisplayName(group), Options = options };
    }

    private static string BuildLabel(InterventionData intervention, bool holdingItem, bool kitOk)
    {
        if (!holdingItem) return $"{intervention.interventionName} (need {intervention.primaryItem?.itemName ?? "item"})";
        if (!kitOk) return $"{intervention.interventionName} (missing kit)";
        return intervention.interventionName;
    }
}
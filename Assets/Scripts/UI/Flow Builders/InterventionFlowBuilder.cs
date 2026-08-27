using System;
using System.Collections.Generic;

public static class InterventionFlowBuilder
{
    public static ListScreenRequest BuildGroupRequest(PatientController patient, PlayerInventory inventory, InterventionDatabase interventionDb, DrugInteractionRuleDatabase interactionDb, UINavigator nav, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (InterventionGroup group in Enum.GetValues(typeof(InterventionGroup)))
        {
            InterventionGroup captured = group;
            options.Add(new ListOption
            {
                Label = InterventionCategoryGroups.DisplayName(captured),
                OnSelected = () => nav.Push(ScreenIds.InterventionListSelect, BuildListRequest(patient, inventory, interventionDb, interactionDb, nav, captured, services))
            });
        }
        return new ListScreenRequest { Title = $"Interventions for {patient.name}", Options = options };
    }

    private static ListScreenRequest BuildListRequest(PatientController patient, PlayerInventory inventory, InterventionDatabase interventionDb, DrugInteractionRuleDatabase interactionDb, UINavigator nav, InterventionGroup group, IGameServices services)
    {
        var matching = interventionDb.allInterventions.FindAll(i => i != null && InterventionCategoryGroups.GetGroup(i.category) == group);
        var options = new List<ListOption>();
        foreach (var intervention in matching)
        {
            InterventionData captured = intervention;
            bool holdingItem = !captured.requiresPrimaryItem || inventory.items.Exists(s => s.data == captured.primaryItem);
            var kitCheck = KitRequirementChecker.Check(captured.proceduralKitRequirements, inventory);
            var missingPrereq = services.SafetyChecker.FindMissingPriorIntervention(patient, captured.requiresPriorInterventions);
            var precond = services.SafetyChecker.Check(captured.safetyPreconditions, patient);
            bool canProceed = holdingItem && kitCheck.canProceed && missingPrereq == null && precond.allChecked;

            options.Add(new ListOption
            {
                Label = BuildLabel(captured, holdingItem, kitCheck.canProceed, missingPrereq, precond),
                Interactable = canProceed,
                OnSelected = () =>
                {
                    services.InterventionProcessor.Perform(patient, captured, inventory, interactionDb);
                    nav.CloseAll();
                }
            });
        }
        if (options.Count == 0) options.Add(new ListOption { Label = "Nothing available in this category.", Interactable = false });
        return new ListScreenRequest { Title = InterventionCategoryGroups.DisplayName(group), Options = options };
    }

    private static string BuildLabel(InterventionData intervention, bool holdingItem, bool kitOk, InterventionData missingPrereq, SafetyPreconditionChecker.PrecondResult precond)
    {
        if (!holdingItem) return $"{intervention.interventionName} (need {intervention.primaryItem?.itemName ?? "item"})";
        if (!kitOk) return $"{intervention.interventionName} (missing kit)";
        if (missingPrereq != null) return $"{intervention.interventionName} (requires {missingPrereq.interventionName} first)";
        if (!precond.allChecked)
        {
            string reason = !string.IsNullOrEmpty(precond.unchecked_[0].warningIfMissing)
                ? precond.unchecked_[0].warningIfMissing
                : $"check {precond.unchecked_[0].requiredTest?.testComponentName} first";
            return $"{intervention.interventionName} ({reason})";
        }
        if (!precond.allSafe) return $"{intervention.interventionName} ??? ({precond.violated[0].requiredTest?.testComponentName} out of range)";
        return intervention.interventionName;
    }
}

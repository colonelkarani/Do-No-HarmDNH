using System.Collections.Generic;

public static class BedsideTestFlowBuilder
{
    public static ListScreenRequest BuildRequest(PatientController patient, PlayerInventory inventory, BedsideTestDatabase database, IGameServices services, UINavigator nav)
    {
        var options = new List<ListOption>();
        foreach (var test in database.allBedsideTests)
        {
            if (test == null) continue;
            bool canPerform;
            string label = test.testName;

            if (test.requiresDockedMachine)
            {
                bool machinePresent = services.Machines.FindDockedAt(patient.currentStation, test.requiredMachineType) != null;
                canPerform = machinePresent;
                if (!machinePresent) label += $" (bring {test.requiredMachineType} machine)";
            }
            else
            {
                bool hasPrimary = test.primaryItem == null || inventory.items.Exists(s => s.data == test.primaryItem);
                var kitCheck = KitRequirementChecker.Check(test.consumableKitRequirements, inventory);
                canPerform = hasPrimary && kitCheck.canProceed;
                if (!hasPrimary) label += $" (need {test.primaryItem?.itemName})";
                else if (!kitCheck.canProceed) label += " (missing consumables)";
            }

            bool alreadyDone = services.BedsideResults.HasPerformed(patient, test);
            if (alreadyDone) label += " (Done)";

            BedsideTestData captured = test;
            options.Add(new ListOption
            {
                Label = label,
                Interactable = canPerform && !alreadyDone,
                OnSelected = () =>
                {
                    services.BedsidePerformer.PerformTest(patient, captured, inventory, services.BedsideResults, services.Machines);
                    nav.CloseAll();
                }
            });
        }
        if (options.Count == 0) options.Add(new ListOption { Label = "No bedside tests available.", Interactable = false });
        return new ListScreenRequest { Title = "Bedside Tests", Options = options };
    }
}

using System.Collections.Generic;

public static class BedsideTestFlowBuilder
{
    public static ListScreenRequest BuildRequest(
    PatientController patient,
    PlayerInventory inventory,
    BedsideTestDatabase database,
    PlayerBedsideResults resultStore,
    UINavigator nav)
{
    var options = new List<ListOption>();

    foreach (var test in database.allBedsideTests)
    {
        if (test == null) continue;

        bool hasPrimary = test.primaryItem == null || inventory.items.Exists(s => s.data == test.primaryItem);
        var kitCheck = KitRequirementChecker.Check(test.consumableKitRequirements, inventory);
        bool canPerform = hasPrimary && kitCheck.canProceed;

        string label = test.testName;
        if (!hasPrimary) label += $" (need {test.primaryItem?.itemName})";
        else if (!kitCheck.canProceed) label += " (missing consumables)";

        bool alreadyDone = resultStore != null && resultStore.HasPerformed(patient, test);
        if (alreadyDone) label += " (Done)";

        BedsideTestData captured = test;
        options.Add(new ListOption
        {
            Label = label,
            Interactable = canPerform && !alreadyDone,
            OnSelected = () =>
            {
                BedsideTestPerformer.PerformTest(patient, captured, inventory, resultStore);
                nav.CloseAll();
            }
        });
    }

    if (options.Count == 0)
        options.Add(new ListOption { Label = "No bedside tests available.", Interactable = false });

    return new ListScreenRequest { Title = "Bedside Tests", Options = options };
}
}
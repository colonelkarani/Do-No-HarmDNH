using System.Collections.Generic;

public static class DrawSampleFlowBuilder
{
    public static ListScreenRequest BuildSourceRequest(PatientController patient, PlayerInventory inventory, UINavigator nav, SampleCollectionKitDatabase kitDb, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (var kit in kitDb.allKits)
        {
            if (kit == null) continue;
            SampleCollectionKit captured = kit;
            int containerCount = inventory.items.FindAll(s => captured.validContainers.Contains(s.data)).Count;
            var kitCheck = KitRequirementChecker.Check(captured.sharedRequirements, inventory);
            bool canProceed = containerCount > 0 && kitCheck.canProceed;
            string label = captured.sourceType.ToString();
            if (containerCount == 0) label += " (need a tube)";
            else if (!kitCheck.canProceed) label += " (missing items)";
            else label += $" ??? {containerCount} tube{(containerCount > 1 ? "s" : "")} held";
            options.Add(new ListOption
            {
                Label = label,
                Interactable = canProceed,
                OnSelected = () =>
                {
                    services.SampleCollector.TryCollectSample(patient, captured, inventory);
                    nav.CloseAll();
                }
            });
        }
        return new ListScreenRequest { Title = "Draw Sample ??? Select Source", Options = options };
    }
}

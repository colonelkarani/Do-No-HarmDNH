using System;
using System.Collections.Generic;

public static class DrawSampleFlowBuilder
{
    public static ListScreenRequest BuildSourceRequest(PatientController patient, PlayerInventory inventory, UINavigator nav, SampleCollectionKitDatabase kitDb)
    {
        var options = new List<ListOption>();
        foreach (var kit in kitDb.allKits)
        {
            if (kit == null) continue;
            SampleCollectionKit captured = kit;
            var kitCheck = KitRequirementChecker.Check(captured.requiredKitItems, inventory);
            options.Add(new ListOption
            {
                Label = kitCheck.canProceed ? captured.sourceType.ToString() : $"{captured.sourceType} (missing items)",
                Interactable = kitCheck.canProceed,
                OnSelected = () =>
                {
                    LabSampleCollector.TryCollectSample(patient, captured, inventory);
                    nav.CloseAll();
                }
            });
        }
        return new ListScreenRequest { Title = "Draw Sample — Select Source", Options = options };
    }
    // BuildPanelRequest deleted — panel choice no longer happens here.
}
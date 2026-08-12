using System;
using System.Collections.Generic;

public static class DrawSampleFlowBuilder
{
    public static ListScreenRequest BuildSourceRequest(PatientController patient, PlayerInventory inventory, UINavigator nav, LabPanelDatabase db)
    {
        var options = new List<ListOption>();

        foreach (SampleSourceType source in Enum.GetValues(typeof(SampleSourceType)))
        {
            SampleSourceType captured = source;
            options.Add(new ListOption
            {
                Label = captured.ToString(),
                OnSelected = () => nav.Push(ScreenIds.DrawSamplePanelSelect, BuildPanelRequest(patient, inventory, captured, db))
            });
        }

        return new ListScreenRequest { Title = "Draw Sample — Select Source", Options = options };
    }

    public static ListScreenRequest BuildPanelRequest(PatientController patient, PlayerInventory inventory, SampleSourceType source, LabPanelDatabase db)
    {
        var options = new List<ListOption>();

        foreach (var panel in db.allLabPanels)
        {
            if (panel == null || panel.requiredSampleSource != source) continue;

            bool alreadyOrdered = PlayerLabOrders.Instance != null &&
                PlayerLabOrders.Instance.WasOrderedThisStage(patient, panel, patient.currentStageIndex);

            LabPanelTemplate captured = panel;
            options.Add(new ListOption
            {
                Label = alreadyOrdered ? $"{panel.panelName} (Ordered)" : panel.panelName,
                Interactable = !alreadyOrdered,
                OnSelected = () => LabSampleCollector.TryCollectSample(patient, captured, inventory)
            });
        }

        return new ListScreenRequest { Title = $"{source} — Select Test", Options = options };
    }
}
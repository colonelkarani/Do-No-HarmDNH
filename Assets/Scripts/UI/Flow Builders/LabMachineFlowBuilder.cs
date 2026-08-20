using System.Collections.Generic;

public static class LabMachineFlowBuilder
{
    public static ListScreenRequest BuildRequest(LabMachineStation machine, SampleInstance sample, UINavigator nav)
    {
        var patient = sample.sourcePatient;
        var options = new List<ListOption>();

        foreach (var panel in machine.compatiblePanels)
        {
            if (panel == null || panel.requiredSampleSource != sample.sourceType) continue;

            bool alreadyOrdered = patient != null && PlayerLabOrders.Instance != null &&
                PlayerLabOrders.Instance.WasOrderedThisStage(patient, panel, sample.stageIndexAtCollection);

            LabPanelTemplate captured = panel;
            options.Add(new ListOption
            {
                Label = alreadyOrdered ? $"{panel.panelName} (Ordered)" : panel.panelName,
                Interactable = !alreadyOrdered,
                OnSelected = () =>
                {
                    machine.RunPanel(sample, captured);
                    // Rebuild in place — same sample, next test, no closing the menu.
                    nav.Replace(ScreenIds.LabMachineTestSelect, BuildRequest(machine, sample, nav));
                }
            });
        }

        if (options.Count == 0)
            options.Add(new ListOption { Label = "No tests available for this sample.", Interactable = false });

        return new ListScreenRequest { Title = $"{sample.sourceType} Sample — Select Test", Options = options };
    }
}
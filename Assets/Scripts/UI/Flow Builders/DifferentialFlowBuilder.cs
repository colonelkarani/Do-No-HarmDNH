using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class DifferentialFlowBuilder
{
    public static ListScreenRequest BuildSystemRequest(PlayerDiagnosisLogic diagnosisLogic, UINavigator nav, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (MedicalSystem system in Enum.GetValues(typeof(MedicalSystem)))
        {
            MedicalSystem captured = system;
            options.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.DifferentialListSelect, BuildDifferentialListRequest(diagnosisLogic, captured, nav, services))
            });
        }
        return new ListScreenRequest { Title = "Select System", Options = options };
    }

    public static ListScreenRequest BuildDifferentialListRequest(PlayerDiagnosisLogic diagnosisLogic, MedicalSystem system, UINavigator nav, IGameServices services)
    {
        var candidates = diagnosisLogic.globalDatabase.GetBySystem(system);
        var options = new List<ListOption>();
        foreach (var diff in candidates)
        {
            if (diff == null) continue;
            DifferentialData captured = diff;
            bool alreadyAdded = diagnosisLogic.activeDifferentials.Exists(w => w.data == captured);
            options.Add(new ListOption
            {
                Label = alreadyAdded ? $"{captured.diagnosisName} (Added)" : captured.diagnosisName,
                Interactable = !alreadyAdded,
                OnSelected = () =>
                {
                    diagnosisLogic.AddDifferential(captured);
                    services.Warnings.ShowWarning($"Added {captured.diagnosisName} to differential list.");
                    nav.Replace(ScreenIds.DifferentialListSelect, BuildDifferentialListRequest(diagnosisLogic, system, nav, services));
                }
            });
        }
        if (options.Count == 0) options.Add(new ListOption { Label = "No differentials for this system.", Interactable = false });
        return new ListScreenRequest { Title = $"{FormatEnumName(system.ToString())} ??? Differentials", Options = options };
    }

    public static ListScreenRequest BuildActiveDifferentialsRequest(PlayerDiagnosisLogic diagnosisLogic, UINavigator nav, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (var working in diagnosisLogic.activeDifferentials)
        {
            if (working?.data == null) continue;
            DifferentialData captured = working.data;
            options.Add(new ListOption
            {
                Label = $"{captured.diagnosisName}  (tap to remove)",
                OnSelected = () =>
                {
                    diagnosisLogic.RemoveDifferential(captured);
                    services.Warnings.ShowWarning($"Removed {captured.diagnosisName}.");
                    nav.Replace(ScreenIds.ActiveDifferentialsSelect, BuildActiveDifferentialsRequest(diagnosisLogic, nav, services));
                }
            });
        }
        if (options.Count == 0) options.Add(new ListOption { Label = "No differentials added yet.", Interactable = false });
        return new ListScreenRequest { Title = "Working Differential List", Options = options };
    }

    private static string FormatEnumName(string raw) => Regex.Replace(raw, "([a-z])([A-Z])", "$1 $2");
}

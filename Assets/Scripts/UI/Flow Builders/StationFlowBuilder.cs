using System.Collections.Generic;

public static class StationFlowBuilder
{
    public static ListScreenRequest BuildRequest(PatientController patient, List<HospitalStation> stations, PlayerController player)
    {
        var options = new List<ListOption>();
        foreach (var station in stations)
        {
            if (station == null) continue;
            HospitalStation captured = station;
            options.Add(new ListOption
            {
                Label = captured.IsOccupied ? $"{captured.DisplayName} (Occupied)" : captured.DisplayName,
                Interactable = !captured.IsOccupied,
                OnSelected = () => patient.OrderToStation(captured, player)
            });
        }
        return new ListScreenRequest { Title = "Send patient to...", Options = options };
    }
}
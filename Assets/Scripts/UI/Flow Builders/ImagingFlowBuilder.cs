using System;
using System.Collections.Generic;

public static class ImagingFlowBuilder
{
    public static ListScreenRequest BuildRegionRequest(PatientController patient, UINavigator nav, ImagingRequestDatabase db, ImagingModality modality, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (BodyRegion region in Enum.GetValues(typeof(BodyRegion)))
        {
            BodyRegion captured = region;
            options.Add(new ListOption
            {
                Label = captured.ToString(),
                OnSelected = () => nav.Push(ScreenIds.ImagingRequestSelect, BuildRequestRequest(patient, db, modality, captured, services))
            });
        }
        return new ListScreenRequest { Title = "Select Body Region", Options = options };
    }

    public static ListScreenRequest BuildRequestRequest(PatientController patient, ImagingRequestDatabase db, ImagingModality modality, BodyRegion region, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (var request in db.allImagingRequests)
        {
            if (request == null || request.modality != modality || request.bodyRegion != region) continue;
            bool alreadyOrdered = services.ImagingResults.WasOrdered(patient, request);
            bool prereqOk = services.SafetyChecker.HasPriorIntervention(patient, request.requiresPriorIntervention);
            string prereqTag = !prereqOk ? $" (administer {request.requiresPriorIntervention.interventionName} first)" : "";
            ImagingRequestTemplate captured = request;
            options.Add(new ListOption
            {
                Label = alreadyOrdered ? $"{request.requestName} (Ordered)" : $"{request.requestName}{prereqTag}",
                Interactable = !alreadyOrdered && prereqOk,
                OnSelected = () => services.ImagingProcessor.StartImaging(patient, captured)
            });
        }
        return new ListScreenRequest { Title = $"{region} ??? Select Study", Options = options };
    }
}

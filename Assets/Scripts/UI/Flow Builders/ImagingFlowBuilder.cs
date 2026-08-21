using System;
using System.Collections.Generic;

public static class ImagingFlowBuilder
{
    public static ListScreenRequest BuildRegionRequest(PatientController patient, UINavigator nav, ImagingRequestDatabase db, ImagingModality modality)
    {
        var options = new List<ListOption>();

        foreach (BodyRegion region in Enum.GetValues(typeof(BodyRegion)))
        {
            BodyRegion captured = region;
            options.Add(new ListOption
            {
                Label = captured.ToString(),
                OnSelected = () => nav.Push(ScreenIds.ImagingRequestSelect, BuildRequestRequest(patient, db, modality, captured))
            });
        }

        return new ListScreenRequest { Title = "Select Body Region", Options = options };
    }

public static ListScreenRequest BuildRequestRequest(PatientController patient, ImagingRequestDatabase db, ImagingModality modality, BodyRegion region)
{
    var options = new List<ListOption>();
    foreach (var request in db.allImagingRequests)
    {
        if (request == null || request.modality != modality || request.bodyRegion != region) continue;

        bool alreadyOrdered = PlayerImagingResults.Instance != null &&
            PlayerImagingResults.Instance.WasOrdered(patient, request);

        bool prereqOk = SafetyPreconditionChecker.HasPriorIntervention(patient, request.requiresPriorIntervention);
        string prereqTag = !prereqOk ? $" (administer {request.requiresPriorIntervention.interventionName} first)" : "";

        ImagingRequestTemplate captured = request;
        options.Add(new ListOption
        {
            Label = alreadyOrdered ? $"{request.requestName} (Ordered)" : $"{request.requestName}{prereqTag}",
            Interactable = !alreadyOrdered && prereqOk,
            OnSelected = () => ImagingProcessor.Instance?.StartImaging(patient, captured)
        });
    }
    return new ListScreenRequest { Title = $"{region} — Select Study", Options = options };
}
}
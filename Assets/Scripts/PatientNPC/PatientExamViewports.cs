using UnityEngine;
using System.Collections.Generic;

public class PatientExamViewpoints : MonoBehaviour
{
    [System.Serializable]
    public class Viewpoint
    {
        public BodyRegion region;
        public Transform cameraPoint;   // hand-placed, opposite the body, already facing in
        public Transform hotspotMarker; // hand-placed on the skin — also the click target
    }
    public GameObject hotspotContainer; // parent of all HotspotMarker objects — assign in Inspector

private void Awake()
{
    if (hotspotContainer != null) hotspotContainer.SetActive(false);
}

    public BodyRegion defaultRegion = BodyRegion.Chest;
    [SerializeField] private List<Viewpoint> viewpoints = new List<Viewpoint>();

    public Viewpoint GetViewpoint(BodyRegion region)
    {
        foreach (var vp in viewpoints)
            if (vp.region == region) return vp;

        Debug.LogWarning($"No viewpoint set up for {region} on {name}");
        return null;
    }
}
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewImagingRequest", menuName = "DoNoHarm/Database/Imaging Request")]
public class ImagingRequestTemplate : ScriptableObject
{
    [Header("Identity")]
    public string requestName; // e.g. "Chest X-Ray (PA)"
    public ImagingModality modality;
    public BodyRegion bodyRegion; // reuses your existing enum

    [Header("Requirements")]
    [Tooltip("e.g. lead apron for X-ray, contrast agent for CT")]
    public List<KitRequirement> requiredKitItems = new List<KitRequirement>();

    [Header("Timing")]
    public float processingDuration = 15f;
}
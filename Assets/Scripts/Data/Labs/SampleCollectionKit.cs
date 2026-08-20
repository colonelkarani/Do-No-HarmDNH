using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewSampleKit", menuName = "DoNoHarm/Database/Sample Collection Kit")]
public class SampleCollectionKit : ScriptableObject
{
    [Tooltip("e.g. VenousBlood, Urine — what this kit draws")]
    public SampleSourceType sourceType;
    [Tooltip("The physical items needed to collect this sample. Exactly one must be marked isSampleContainer.")]
    public List<KitRequirement> requiredKitItems = new List<KitRequirement>();
}
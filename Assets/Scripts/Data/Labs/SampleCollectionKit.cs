using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewSampleKit", menuName = "DoNoHarm/Database/Sample Collection Kit")]
public class SampleCollectionKit : ScriptableObject
{
    [Tooltip("e.g. VenousBlood, Urine — what this kit draws")]
    public SampleSourceType sourceType;

    [Tooltip("Consumables needed once per draw, regardless of how many tubes get filled " +
             "(e.g. Swab, Gloves, Tourniquet, Needle).")]
    public List<KitRequirement> sharedRequirements = new List<KitRequirement>();

    [Tooltip("Every container type valid for this draw (e.g. EDTA Tube, Heparin Tube, Plain Tube). " +
             "Every matching tube currently in your pocket gets filled in one action — " +
             "no need to go back for the swab/gloves again per tube type.")]
    public List<ItemData> validContainers = new List<ItemData>();
}
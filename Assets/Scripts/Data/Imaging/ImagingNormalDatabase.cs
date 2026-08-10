using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalNormalImagingDB", menuName = "DoNoHarm/Database/Normal Imaging Database")]
public class ImagingNormalDatabase : ScriptableObject
{
    [System.Serializable]
    public class NormalImagingEntry
    {
        public ImagingModality modality;
        public BodyRegion bodyRegion;

        [Tooltip("A few normal-variant images for this modality+region — one is picked at random")]
        public List<Sprite> normalImages = new List<Sprite>();

        [TextArea(2, 4)]
        [Tooltip("Stock report text shown when this normal image is used")]
        public string normalReportText = "No acute abnormality identified.";
    }

    public List<NormalImagingEntry> entries = new List<NormalImagingEntry>();

    public NormalImagingEntry GetEntry(ImagingModality modality, BodyRegion region)
    {
        return entries.Find(e => e.modality == modality && e.bodyRegion == region);
    }
}
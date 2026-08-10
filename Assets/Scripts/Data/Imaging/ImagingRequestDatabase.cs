using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalImagingDB", menuName = "DoNoHarm/Database/Imaging Request Database")]
public class ImagingRequestDatabase : ScriptableObject
{
    public List<ImagingRequestTemplate> allImagingRequests = new List<ImagingRequestTemplate>();
}
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalSampleKitDB", menuName = "DoNoHarm/Database/Sample Collection Kit Database")]
public class SampleCollectionKitDatabase : ScriptableObject
{
    public List<SampleCollectionKit> allKits = new List<SampleCollectionKit>();
}
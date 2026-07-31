using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalLabDB", menuName = "DoNoHarm/Database/LabTestDatabase")]
public class LabTestDatabase : ScriptableObject
{
    [Tooltip("Add every lab test your game supports here. Build it once, reference it forever.")]
    public List<LabTestTemplate> allLabTests = new List<LabTestTemplate>();
}
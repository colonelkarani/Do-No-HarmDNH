using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalBedsideTestDB", menuName = "DoNoHarm/Database/Bedside Test Database")]
public class BedsideTestDatabase : ScriptableObject
{
    public List<BedsideTestData> allBedsideTests = new List<BedsideTestData>();
}
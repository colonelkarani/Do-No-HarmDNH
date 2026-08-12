using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalAllergenDB", menuName = "DoNoHarm/Database/Allergen Database")]
public class AllergenDatabase : ScriptableObject
{
    [Tooltip("Master list of every allergen your game can reference. Build it once, reference it forever.")]
    public List<AllergenData> allAllergens = new List<AllergenData>();
}
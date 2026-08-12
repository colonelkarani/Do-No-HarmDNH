using UnityEngine;

[CreateAssetMenu(fileName = "NewAllergen", menuName = "DoNoHarm/Database/Allergen")]
public class AllergenData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("e.g. 'Penicillin', 'Latex', 'Shellfish', 'NSAIDs'")]
    public string allergenName;

    [TextArea(2, 3)]
    [Tooltip("Optional chart-note flavour text, e.g. 'Severe - prior anaphylaxis on record'")]
    public string chartNote;
}
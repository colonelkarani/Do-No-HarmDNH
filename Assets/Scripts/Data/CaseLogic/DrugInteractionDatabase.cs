// =========================================================================
// FILE: DrugInteractionDatabase.cs
// PURPOSE: Collects all DrugInteractionRule ScriptableObjects into one place.
//          Mirrors LabPanelDatabase, DifferentialDatabase — same pattern.
//          The executor receives a reference to this at runtime.
// =========================================================================

using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalDrugInteractionDB", menuName = "DoNoHarm/Database/Drug Interaction Database")]
public class DrugInteractionDatabase : ScriptableObject
{
    [Tooltip("Add every DrugInteractionRule you've authored. The executor iterates this list when checking interactions.")]
    public List<DrugInteractionRule> allRules = new List<DrugInteractionRule>();

    /// <summary>
    /// Convenience lookup — finds all rules where a specific drug appears
    /// as EITHER the existing drug or the newly administered drug.
    /// Useful for validation/debugging in the editor.
    /// </summary>
    public List<DrugInteractionRule> GetRulesInvolving(InterventionData drug)
    {
        if (drug == null) return new List<DrugInteractionRule>();
        return allRules.FindAll(r =>
            r != null &&
            (r.drugAlreadyInSystem == drug || r.newlyAdministeredDrug == drug));
    }
}
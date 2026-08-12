using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalInteractionDB", menuName = "DoNoHarm/Database/Drug Interaction Database")]
public class DrugInteractionRuleDatabase : ScriptableObject
{
    public List<DrugInteractionRule> allRules = new List<DrugInteractionRule>();

    public DrugInteractionRule FindRule(InterventionData existing, InterventionData incoming)
    {
        return allRules.Find(r => r.drugAlreadyInSystem == existing && r.newlyAdministeredDrug == incoming);
    }
}
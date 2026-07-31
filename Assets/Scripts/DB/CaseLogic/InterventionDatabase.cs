using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalInterventionDB", menuName = "DoNoHarm/Database/Intervention Database")]
public class InterventionDatabase : ScriptableObject
{
    [Tooltip("Master list of EVERY drug, procedure, and action the doctor can perform")]
    public List<InterventionData> allInterventions = new List<InterventionData>();
}
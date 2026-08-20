using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CaseDefinition
{
    public PatientProfile profile;
    public PatientCondition condition;

    [Tooltip("Which character model prefabs can play this case (matching age/sex/build). " +
             "Each must already be a full patient prefab — PatientController, PatientVitalsController, " +
             "NavMeshAgent, Rigidbody, PatientInteract, PatientExamViewpoints — with condition/profile left empty.")]
    public List<GameObject> compatibleModels = new List<GameObject>();
}

[CreateAssetMenu(fileName = "GlobalCaseDB", menuName = "DoNoHarm/Database/Case Database")]
public class PatientCaseDatabase : ScriptableObject
{
    public List<CaseDefinition> allCases = new List<CaseDefinition>();
}
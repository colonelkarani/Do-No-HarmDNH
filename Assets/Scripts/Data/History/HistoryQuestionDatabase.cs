using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalHistoryDB", menuName = "DoNoHarm/Database/History Question Database")]
public class HistoryQuestionDatabase : ScriptableObject
{
    [Tooltip("Master list of all questions across every system")]
    public List<HistoryQuestionTemplate> allQuestions = new List<HistoryQuestionTemplate>();

 /// <summary>
    /// Returns any question that includes the requested MedicalSystem in its list.
    /// </summary>
    public List<HistoryQuestionTemplate> GetQuestionsBySystem(MedicalSystem targetSystem)
    {
        return allQuestions.FindAll(q => 
            q != null && 
            q.applicableSystems != null && 
            q.applicableSystems.Contains(targetSystem)
        );
    }
}
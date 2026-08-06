using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalHistoryDB", menuName = "DoNoHarm/Database/History Question Database")]
public class HistoryQuestionDatabase : ScriptableObject
{
    [Tooltip("Master list of all questions across every system")]
    public List<HistoryQuestionTemplate> allQuestions = new List<HistoryQuestionTemplate>();

    public List<HistoryQuestionTemplate> GetQuestionsBySystem(MedicalSystem targetSystem)
    {
        // Returns all questions that match the selected medical system
        return allQuestions.FindAll(q => q != null && q.system == targetSystem);
    }  
}
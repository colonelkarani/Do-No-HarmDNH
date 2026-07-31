using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalHistoryDB", menuName = "DoNoHarm/Database/History Question Database")]
public class HistoryQuestionDatabase : ScriptableObject
{
    public List<HistoryQuestionTemplate> allQuestions = new List<HistoryQuestionTemplate>();
}
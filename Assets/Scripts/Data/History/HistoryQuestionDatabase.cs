using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalHistoryDB", menuName = "DoNoHarm/Database/History Question Database")]
public class HistoryQuestionDatabase : ScriptableObject
{
    [Tooltip("Master list of all questions across every category")]
    public List<HistoryQuestionTemplate> allQuestions = new List<HistoryQuestionTemplate>();

    /// <summary>
    /// Questions belonging to a specific clerking section (Chief Complaint, PMH, etc.)
    /// </summary>
    public List<HistoryQuestionTemplate> GetQuestionsByCategory(HistoryCategory targetCategory)
    {
        return allQuestions.FindAll(q => q != null && q.category == targetCategory);
    }

    /// <summary>
    /// Review of Systems questions for a specific body system.
    /// </summary>
    public List<HistoryQuestionTemplate> GetQuestionsBySystem(MedicalSystem targetSystem)
    {
        return allQuestions.FindAll(q =>
            q != null &&
            q.category == HistoryCategory.ReviewOfSystems &&
            q.applicableSystems != null &&
            q.applicableSystems.Contains(targetSystem)
        );
    }
}
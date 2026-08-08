using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalExamDB", menuName = "DoNoHarm/Database/Examination Database")]
public class ExaminationDatabase : ScriptableObject
{
    public List<ExaminationTemplate> allExaminations = new List<ExaminationTemplate>();

    /// <summary>
    /// All sites for a system, regardless of exam type — used for the top-level system menu.
    /// </summary>
    public List<ExaminationTemplate> GetSitesBySystem(MedicalSystem targetSystem)
    {
        return allExaminations.FindAll(e =>
            e != null && e.system == targetSystem);
    }

    /// <summary>
    /// Sites for a system AND a specific exam type — this is what drives your
    /// "on palpating the heart you can look at this and this" sub-menu.
    /// </summary>
    public List<ExaminationTemplate> GetSitesBySystemAndType(MedicalSystem targetSystem, ExamType targetType)
    {
        return allExaminations.FindAll(e =>
            e != null && e.system == targetSystem && e.examType == targetType);
    }
}
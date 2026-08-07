using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalExamDB", menuName = "DoNoHarm/Database/Examination Database")]
public class ExaminationDatabase : ScriptableObject
{
    public List<ExaminationTemplate> allExaminations = new List<ExaminationTemplate>();
}
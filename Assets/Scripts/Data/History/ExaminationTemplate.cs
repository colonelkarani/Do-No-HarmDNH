using UnityEngine;

[CreateAssetMenu(fileName = "NewExamination", menuName = "DoNoHarm/Database/Examination Template")]
public class ExaminationTemplate : ScriptableObject
{
    [Header("Identity")]
    public string findingName; // e.g., "Left Lower Lobe Crackles", "McBurney's Tenderness"
    public MedicalSystem system;
    public ExamType examType; // Inspection, Palpation, Auscultation, Percussion
    
    [Tooltip("Be hyper-specific: 'Left 5th Intercostal Space Midclavicular Line'")]
    public string specificBodyPart;

    [Header("Requirements")]
    [Tooltip("What tool must the player be HOLDING to perform this exam? ")]
    public ItemData requiredTool; // Stethoscope, Penlight, Ophthalmoscope, etc.

    [Header("Examination Nuance")]
    public ExamCondition conditionModifier = ExamCondition.AlwaysPresent;
    public ExamAction requiredAction = ExamAction.None;
}
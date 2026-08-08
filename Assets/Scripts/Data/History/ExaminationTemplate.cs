using UnityEngine;

[CreateAssetMenu(fileName = "NewExamination", menuName = "DoNoHarm/Database/Examination Template")]
public class ExaminationTemplate : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("e.g. 'Aortic Area', 'McBurney's Point', 'Costovertebral Angle'")]
    public MedicalSystem system;
    public ExamType examType; // Inspection, Palpation, Auscultation, Percussion — this is your grouping axis
    [Tooltip("Be hyper-specific: 'Left 5th Intercostal Space Midclavicular Line'")]
    public string specificBodyPart;

    [Header("Requirements")]
    [Tooltip("What tool must the player be HOLDING to perform this exam?")]
    public ItemData requiredTool;

    [Header("Examination Nuance")]
    public ExamCondition conditionModifier = ExamCondition.AlwaysPresent;
    public ExamAction requiredAction = ExamAction.None;

    [Header("Default Response")]
    [TextArea(2, 3)]
    [Tooltip("What the player sees/hears if THIS patient's case doesn't override it")]
    public string defaultNegativeFinding = "No abnormality detected.";
}
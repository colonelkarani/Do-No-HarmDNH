using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewDifferential", menuName = "DoNoHarm/Database/Differential")]
public class DifferentialData : ScriptableObject
{
    [Header("Identity")]
    public MedicalSystem system;
    public string diagnosisName; 
    [TextArea(2, 4)] public string shortDescription; 

    [Header("Clinical Reasoning Web")]
    [Tooltip("If the player discovers these findings, this diagnosis becomes highly likely.")]
    public List<ExaminationTemplate> pathognomonicExamSigns = new List<ExaminationTemplate>();
    
    [Tooltip("If the player discovers these history answers, this diagnosis is supported.")]
    public List<HistoryQuestionTemplate> supportingHistoryQuestions = new List<HistoryQuestionTemplate>();

    [Tooltip("If the patient has THESE findings, this diagnosis is RULED OUT.")]
    public List<ExaminationTemplate> redFlagExamRulesOut = new List<ExaminationTemplate>();
    
    [Tooltip("If the patient gives THESE history answers, this diagnosis is ruled out.")]
    public List<HistoryQuestionTemplate> redFlagHistoryRulesOut = new List<HistoryQuestionTemplate>();

    [Header("Standard Workup")]
    [Tooltip("What do you normally order to prove/disprove this?")]
    public List<LabPanelTemplate> standardInvestigations = new List<LabPanelTemplate>();
    public List<ImagingRequestTemplate> standardImaging = new List<ImagingRequestTemplate>();
    public List<BedsideTestData> standardBedsideTests = new List<BedsideTestData>();
}
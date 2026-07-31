using UnityEngine;

public enum HistoryCategory 
{ 
    PresentingComplaint, 
    SystemicReview_GI, 
    SystemicReview_Respiratory, 
    SystemicReview_Cardio, 
    SystemicReview_Neuro,
    PastMedical, 
    DrugsAndAllergies, 
    SocialHistory, 
    FamilyHistory 
}

[CreateAssetMenu(fileName = "NewHistoryQuestion", menuName = "DoNoHarm/Database/History Question")]
public class HistoryQuestionTemplate : ScriptableObject
{
    [Header("Identity")]
    public string questionId; // e.g., "Hx_ChestPain_Onset"
    public HistoryCategory category;
    
    [TextArea(2, 3)]
    [Tooltip("The exact question the player selects to ask the patient")]
    public string questionText; // e.g., "When did the chest pain start?"

    [Header("Hyper-Realistic Details")]
    [Tooltip("If this is a follow-up question, it only appears if the patient answered a specific way to a previous question. Leave blank if it's a primary question.")]
    public string conditionalTriggerId; 
}
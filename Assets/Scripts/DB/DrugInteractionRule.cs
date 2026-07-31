using UnityEngine;

[CreateAssetMenu(fileName = "NewInteractionRule", menuName = "DoNoHarm/Database/Drug Interaction Rule")]
public class DrugInteractionRule : ScriptableObject
{
    [Header("The Culprits")]
    [Tooltip("The drug the patient is already on (e.g., Beta-Blocker)")]
    public InterventionData drugAlreadyInSystem;
    
    [Tooltip("The new drug the doctor just administered (e.g., Epinephrine)")]
    public InterventionData newlyAdministeredDrug;

    [Header("The Consequence")]
    [Tooltip("What happens to the patient?")]
    public AdverseEffect interactionEffect;
    
    [TextArea(2, 4)]
    [Tooltip("Clinical explanation (e.g., 'Beta-blockers blunt the bronchodilatory effects of epinephrine, risking severe hypertensive crisis.')")]
    public string clinicalExplanation;
}
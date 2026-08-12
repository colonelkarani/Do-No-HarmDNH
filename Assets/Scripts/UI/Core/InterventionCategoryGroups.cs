using System.Collections.Generic;

public enum InterventionGroup { Medications, Procedures, LifeSupport, Counselling, HandoffAndAdmin }

public static class InterventionCategoryGroups
{
    public static InterventionGroup GetGroup(InterventionCategory category) => category switch
    {
        InterventionCategory.Pharmacological_Oral or
        InterventionCategory.Pharmacological_IV or
        InterventionCategory.Pharmacological_IM or
        InterventionCategory.Pharmacological_Topical => InterventionGroup.Medications,

        InterventionCategory.Procedure_Surgical or
        InterventionCategory.Procedure_Minor => InterventionGroup.Procedures,

        InterventionCategory.LifeSupport => InterventionGroup.LifeSupport,
        InterventionCategory.Counseling => InterventionGroup.Counselling,
        InterventionCategory.Handoff or
        InterventionCategory.Administrative => InterventionGroup.HandoffAndAdmin,

        _ => InterventionGroup.Procedures
    };

    public static string DisplayName(InterventionGroup group) => group switch
    {
        InterventionGroup.Medications => "Medications",
        InterventionGroup.Procedures => "Procedures",
        InterventionGroup.LifeSupport => "Life Support",
        InterventionGroup.Counselling => "Counselling",
        InterventionGroup.HandoffAndAdmin => "Handoff / Admin",
        _ => group.ToString()
    };
}
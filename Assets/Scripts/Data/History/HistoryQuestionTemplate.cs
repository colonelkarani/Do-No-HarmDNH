using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewHistoryQuestion", menuName = "DoNoHarm/Database/History Question")]
public class HistoryQuestionTemplate : ScriptableObject
{
    [Header("Identity")]
    public string questionId; // e.g., "Hx_ChestPain_Onset"

    [Tooltip("Which clerking section this question belongs to")]
    public HistoryCategory category;

    [Tooltip("Only used when category is ReviewOfSystems — which systems this question applies to")]
    public List<MedicalSystem> applicableSystems = new List<MedicalSystem>();

    [TextArea(2, 3)]
    [Tooltip("The exact question the player selects to ask the patient")]
    public string questionText;

    [Header("Default Response")]
    [TextArea(2, 3)]
    [Tooltip("What the patient says if this symptom is NOT present in their case")]
    public string defaultNegativeAnswer = "No, I've been breathing fine.";

    [Tooltip("Short chart-note version for the tablet (e.g. 'No chest pain'). Leave empty to reuse the answer above.")]
    public string defaultNegativeChartNote;

    [Header("Nested / Follow-Up Rules")]
    [Tooltip("Leave empty for top-level questions. Drag the parent question here for follow-ups.")]
    public HistoryQuestionTemplate parentQuestionRequirement;

    [Tooltip("If true, this follow-up ONLY unlocks if the parent question returned a POSITIVE finding.")]
    public bool requiresPositiveParentAnswer = true;
}
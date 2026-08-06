using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Text;

public class PlayerTabletHistory : MonoBehaviour
{
    public static PlayerTabletHistory Instance { get; private set; }

    [Header("Input")]
    [SerializeField] private InputActionReference viewLogAction; // bind to Tab

    private Dictionary<PatientController, PatientTabletRecord> patientRecords = new Dictionary<PatientController, PatientTabletRecord>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    private void OnEnable()
    {
        if (viewLogAction != null) viewLogAction.action.Enable();
    }

    private void OnDisable()
    {
        if (viewLogAction != null) viewLogAction.action.Disable();
    }

    private void Update()
    {
        if (viewLogAction != null && viewLogAction.action.WasPressedThisFrame())
            LogHistory();
    }

    public PatientTabletRecord GetOrCreateRecord(PatientController patient)
    {
        if (!patientRecords.TryGetValue(patient, out var record))
        {
            record = new PatientTabletRecord();
            patientRecords[patient] = record;
        }
        return record;
    }

    /// <summary>
    /// Saves/moves an entry for a specific question on a specific patient.
    /// previousEntry (if any) is removed first so re-toggling doesn't duplicate.
    /// </summary>
    public TabletHistoryEntry SetEntry(PatientController patient, HistoryQuestionTemplate question, TabletHistoryEntry previousEntry, string questionText, string answerText, bool saveAsPositive)
    {
        var record = GetOrCreateRecord(patient);

        if (previousEntry != null)
        {
            record.importantPositives.Remove(previousEntry);
            record.generalFindings.Remove(previousEntry);
        }

        TabletHistoryEntry entry = new TabletHistoryEntry
        {
            patientName = patient.name,
            questionText = questionText,
            answerText = answerText,
            isPositive = saveAsPositive
        };

        if (saveAsPositive)
            record.importantPositives.Add(entry);
        else
            record.generalFindings.Add(entry);

        record.questionEntries[question] = entry;

        Debug.Log($"[Tablet] {patient.name}: Saved to {(saveAsPositive ? "Important Positives" : "Negatives")}: \"{questionText}\" -> \"{answerText}\"");
        return entry;
    }

    public void MarkAsked(PatientController patient, HistoryQuestionTemplate question)
    {
        GetOrCreateRecord(patient).askedQuestions.Add(question);
    }

    public bool WasAsked(PatientController patient, HistoryQuestionTemplate question)
    {
        return patientRecords.TryGetValue(patient, out var record) && record.askedQuestions.Contains(question);
    }

    public TabletHistoryEntry GetEntryFor(PatientController patient, HistoryQuestionTemplate question)
    {
        if (patientRecords.TryGetValue(patient, out var record) && record.questionEntries.TryGetValue(question, out var entry))
            return entry;
        return null;
    }

    private void LogHistory()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== TABLET HISTORY LOG ===");

        foreach (var kvp in patientRecords)
        {
            string patientName = kvp.Key != null ? kvp.Key.name : "Unknown Patient";
            var record = kvp.Value;

            sb.AppendLine($"--- {patientName} ---");

            sb.AppendLine("Important Positives:");
            foreach (var entry in record.importantPositives)
                sb.AppendLine($"  Q: {entry.questionText} | A: {entry.answerText}");

            sb.AppendLine("Negatives:");
            foreach (var entry in record.generalFindings)
                sb.AppendLine($"  Q: {entry.questionText} | A: {entry.answerText}");
        }

        Debug.Log(sb.ToString());
    }
}

[System.Serializable]
public class TabletHistoryEntry
{
    public string patientName;
    public string questionText;
    public string answerText;
    public bool isPositive;
}

public class PatientTabletRecord
{
    public List<TabletHistoryEntry> importantPositives = new List<TabletHistoryEntry>();
    public List<TabletHistoryEntry> generalFindings = new List<TabletHistoryEntry>();
    public Dictionary<HistoryQuestionTemplate, TabletHistoryEntry> questionEntries = new Dictionary<HistoryQuestionTemplate, TabletHistoryEntry>();
    public HashSet<HistoryQuestionTemplate> askedQuestions = new HashSet<HistoryQuestionTemplate>();
}
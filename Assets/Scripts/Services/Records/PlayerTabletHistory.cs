using System.Collections.Generic;

public interface IPlayerTabletHistory
{
    PatientTabletRecord GetOrCreateRecord(PatientController patient);
    TabletHistoryEntry SetEntry(PatientController patient, HistoryQuestionTemplate question, TabletHistoryEntry previousEntry, string questionText, string answerText, bool saveAsPositive);
    void MarkAsked(PatientController patient, HistoryQuestionTemplate question);
    bool WasAsked(PatientController patient, HistoryQuestionTemplate question);
    TabletHistoryEntry GetEntryFor(PatientController patient, HistoryQuestionTemplate question);
    void ClearForPatient(PatientController patient);
}

public class PlayerTabletHistory : IPlayerTabletHistory
{
    private readonly Dictionary<PatientController, PatientTabletRecord> _patientRecords = new();

    public PatientTabletRecord GetOrCreateRecord(PatientController patient)
    {
        if (!_patientRecords.TryGetValue(patient, out var record))
            _patientRecords[patient] = record = new PatientTabletRecord();
        return record;
    }

    public TabletHistoryEntry SetEntry(PatientController patient, HistoryQuestionTemplate question, TabletHistoryEntry previousEntry, string questionText, string answerText, bool saveAsPositive)
    {
        var record = GetOrCreateRecord(patient);
        if (previousEntry != null)
        {
            record.importantPositives.Remove(previousEntry);
            record.generalFindings.Remove(previousEntry);
        }
        var entry = new TabletHistoryEntry
        {
            patientName = patient.name,
            questionText = questionText,
            answerText = answerText,
            isPositive = saveAsPositive
        };
        if (saveAsPositive) record.importantPositives.Add(entry);
        else record.generalFindings.Add(entry);
        record.questionEntries[question] = entry;
        return entry;
    }

    public void MarkAsked(PatientController patient, HistoryQuestionTemplate question) =>
        GetOrCreateRecord(patient).askedQuestions.Add(question);

    public bool WasAsked(PatientController patient, HistoryQuestionTemplate question) =>
        _patientRecords.TryGetValue(patient, out var record) && record.askedQuestions.Contains(question);

    public TabletHistoryEntry GetEntryFor(PatientController patient, HistoryQuestionTemplate question)
    {
        if (_patientRecords.TryGetValue(patient, out var record) && record.questionEntries.TryGetValue(question, out var entry))
            return entry;
        return null;
    }

    public void ClearForPatient(PatientController patient) => _patientRecords.Remove(patient);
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

using System.Collections.Generic;

public interface IPlayerTabletExam
{
    PatientExamTabletRecord GetOrCreateRecord(PatientController patient);
    TabletExamEntry SetEntry(PatientController patient, ExaminationTemplate site, TabletExamEntry previousEntry, string bodyPart, string findingText, bool saveAsPositive);
    void MarkPerformed(PatientController patient, ExaminationTemplate site);
    bool WasPerformed(PatientController patient, ExaminationTemplate site);
    TabletExamEntry GetEntryFor(PatientController patient, ExaminationTemplate site);
    void ClearForPatient(PatientController patient);
}

public class PlayerTabletExam : IPlayerTabletExam
{
    private readonly Dictionary<PatientController, PatientExamTabletRecord> _patientRecords = new();

    public PatientExamTabletRecord GetOrCreateRecord(PatientController patient)
    {
        if (!_patientRecords.TryGetValue(patient, out var record))
            _patientRecords[patient] = record = new PatientExamTabletRecord();
        return record;
    }

    public TabletExamEntry SetEntry(PatientController patient, ExaminationTemplate site, TabletExamEntry previousEntry, string bodyPart, string findingText, bool saveAsPositive)
    {
        var record = GetOrCreateRecord(patient);
        if (previousEntry != null)
        {
            record.importantPositives.Remove(previousEntry);
            record.generalFindings.Remove(previousEntry);
        }
        var entry = new TabletExamEntry
        {
            patientName = patient.name,
            bodyPart = bodyPart,
            findingText = findingText,
            isPositive = saveAsPositive
        };
        if (saveAsPositive) record.importantPositives.Add(entry);
        else record.generalFindings.Add(entry);
        record.siteEntries[site] = entry;
        return entry;
    }

    public void MarkPerformed(PatientController patient, ExaminationTemplate site) =>
        GetOrCreateRecord(patient).performedSites.Add(site);

    public bool WasPerformed(PatientController patient, ExaminationTemplate site) =>
        _patientRecords.TryGetValue(patient, out var record) && record.performedSites.Contains(site);

    public TabletExamEntry GetEntryFor(PatientController patient, ExaminationTemplate site)
    {
        if (_patientRecords.TryGetValue(patient, out var record) && record.siteEntries.TryGetValue(site, out var entry))
            return entry;
        return null;
    }

    public void ClearForPatient(PatientController patient) => _patientRecords.Remove(patient);
}

[System.Serializable]
public class TabletExamEntry
{
    public string patientName;
    public string bodyPart;
    public string findingText;
    public bool isPositive;
}

public class PatientExamTabletRecord
{
    public List<TabletExamEntry> importantPositives = new List<TabletExamEntry>();
    public List<TabletExamEntry> generalFindings = new List<TabletExamEntry>();
    public Dictionary<ExaminationTemplate, TabletExamEntry> siteEntries = new Dictionary<ExaminationTemplate, TabletExamEntry>();
    public HashSet<ExaminationTemplate> performedSites = new HashSet<ExaminationTemplate>();
}

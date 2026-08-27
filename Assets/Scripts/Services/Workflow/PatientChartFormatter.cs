using System.Text;

public interface IPatientChartFormatter
{
    string BuildFullChart(PatientController patient, PatientVitalsController vitals, IPlayerBedsideResults bedsideResults, PlayerDiagnosisLogic diagnosisLogic);
    string BuildHistory(PatientController patient);
    string BuildExam(PatientController patient);
    string BuildLabs(PatientController patient);
    string BuildBedside(PatientController patient, IPlayerBedsideResults bedsideResults);
}

public class PatientChartFormatter : IPatientChartFormatter
{
    private readonly IPlayerTabletHistory _tabletHistory;
    private readonly IPlayerTabletExam _tabletExam;
    private readonly IPlayerLabResults _labResults;
    private readonly IPlayerImagingResults _imagingResults;

    public PatientChartFormatter(IPlayerTabletHistory tabletHistory, IPlayerTabletExam tabletExam, IPlayerLabResults labResults, IPlayerImagingResults imagingResults)
    {
        _tabletHistory = tabletHistory;
        _tabletExam = tabletExam;
        _labResults = labResults;
        _imagingResults = imagingResults;
    }

    public string BuildFullChart(PatientController patient, PatientVitalsController vitals, IPlayerBedsideResults bedsideResults, PlayerDiagnosisLogic diagnosisLogic)
    {
        var sb = new StringBuilder();
        AppendDemographics(sb, patient.profile);
        AppendVitals(sb, vitals);
        AppendBackground(sb, patient.profile);
        AppendHistory(sb, patient);
        AppendExam(sb, patient);
        AppendBedside(sb, patient, bedsideResults);
        AppendLabs(sb, patient);
        AppendImaging(sb, patient);
        AppendAssessment(sb, diagnosisLogic);
        return sb.ToString();
    }

    private void AppendDemographics(StringBuilder sb, PatientProfile profile)
    {
        if (profile == null) return;
        sb.AppendLine($"<b><size=120%>{profile.patientName}</size></b>   {profile.age}yo {profile.sex}");
        if (!string.IsNullOrEmpty(profile.chiefComplaint)) sb.AppendLine($"<b>CC:</b> {profile.chiefComplaint}");
        sb.AppendLine();
    }

    private void AppendVitals(StringBuilder sb, PatientVitalsController vitals)
    {
        sb.AppendLine("<b><u>VITALS</u></b>");
        if (vitals == null) { sb.AppendLine("No vitals available."); sb.AppendLine(); return; }
        sb.AppendLine($"HR {vitals.HeartRate}  |  BP {vitals.SystolicBP}/{vitals.DiastolicBP}  |  SpO2 {vitals.OxygenSaturation:0}%  |  Temp {vitals.Temperature:0.0}°C  |  RR {vitals.RespiratoryRate}");
        if (vitals.InReaction) sb.AppendLine("<color=red><b>⚠ Patient is in active reaction.</b></color>");
        sb.AppendLine();
    }

    private void AppendBackground(StringBuilder sb, PatientProfile profile)
    {
        if (profile == null) return;
        sb.Append("<b>Allergies:</b> ");
        sb.AppendLine(profile.knownAllergies is { Count: > 0 }
            ? string.Join(", ", profile.knownAllergies.ConvertAll(a => a != null ? a.allergenName : "?"))
            : "NKDA");
        sb.Append("<b>Home Meds:</b> ");
        sb.AppendLine(profile.currentHomeMedications is { Count: > 0 }
            ? string.Join(", ", profile.currentHomeMedications.ConvertAll(m => $"{m.medication?.interventionName} ({m.dosageRegimen})"))
            : "None reported");
        sb.Append("<b>PMHx:</b> ");
        sb.AppendLine(profile.pastMedicalHistory is { Count: > 0 } ? string.Join(", ", profile.pastMedicalHistory) : "Noncontributory");
        sb.AppendLine($"<b>Social:</b> {(profile.isSmoker ? "Smoker" : "Non-smoker")}, {profile.alcoholUnitsPerWeek} EtOH units/wk, {(profile.usesRecreationalDrugs ? "recreational drug use reported" : "denies recreational drug use")}");
        sb.AppendLine();
    }

    private void AppendHistory(StringBuilder sb, PatientController patient)
    {
        sb.AppendLine("<b><u>HISTORY</u></b>");
        var record = _tabletHistory.GetOrCreateRecord(patient);
        if (record != null && record.importantPositives.Count > 0)
            foreach (var e in record.importantPositives) sb.AppendLine($"• {e.answerText}");
        else sb.AppendLine("No significant positive history obtained.");
        if (record != null && record.generalFindings.Count > 0)
            sb.AppendLine($"<i><color=#888888>Denies: {string.Join(", ", record.generalFindings.ConvertAll(e => e.questionText))}</color></i>");
        sb.AppendLine();
    }

    private void AppendExam(StringBuilder sb, PatientController patient)
    {
        sb.AppendLine("<b><u>PHYSICAL EXAM</u></b>");
        var record = _tabletExam.GetOrCreateRecord(patient);
        if (record != null && record.importantPositives.Count > 0)
            foreach (var e in record.importantPositives) sb.AppendLine($"• <b>{e.bodyPart}:</b> {e.findingText}");
        else sb.AppendLine("No significant positive findings on exam.");
        if (record != null && record.generalFindings.Count > 0)
            sb.AppendLine($"<i><color=#888888>Otherwise unremarkable: {string.Join(", ", record.generalFindings.ConvertAll(e => e.bodyPart))}</color></i>");
        sb.AppendLine();
    }

    private void AppendBedside(StringBuilder sb, PatientController patient, IPlayerBedsideResults bedsideResults)
    {
        var list = bedsideResults?.GetResultsFor(patient);
        if (list == null || list.Count == 0) return;
        sb.AppendLine("<b><u>BEDSIDE TESTS</u></b>");
        foreach (var r in list)
        {
            if (r.test != null && r.test.IsPanel)
            {
                sb.AppendLine($"<b>{r.test.testName}</b>");
                foreach (var c in r.componentResults)
                {
                    string flag = c.isAbnormal ? " <color=red>⚠</color>" : "";
                    string name = c.componentTemplate != null ? c.componentTemplate.componentName : "?";
                    string units = c.componentTemplate != null ? c.componentTemplate.units : "";
                    string valueLine = string.IsNullOrEmpty(units) ? c.patientValue : $"{c.patientValue} {units}";
                    sb.AppendLine($"  {name}: {valueLine}{flag}");
                }
            }
            else
            {
                string flag = r.isAbnormal ? " <color=red>⚠</color>" : "";
                sb.AppendLine($"{r.test.testName}: {r.patientValue} {r.test.units}{flag}");
            }
        }
        sb.AppendLine();
    }

    private void AppendLabs(StringBuilder sb, PatientController patient)
    {
        var labResults = _labResults.GetResultsFor(patient);
        if (labResults == null || labResults.Count == 0) return;
        sb.AppendLine("<b><u>LABS</u></b>");
        foreach (var panelResult in labResults)
        {
            sb.AppendLine($"<b>{panelResult.panelTemplate.panelName}</b>");
            foreach (var component in panelResult.componentResults)
            {
                string units = component.componentTemplate.units;
                string valueWithUnits = string.IsNullOrEmpty(units) ? component.patientValue : $"{component.patientValue} {units}";
                string flag = component.isAbnormal ? $"<color=red>{valueWithUnits} ⚠</color>" : valueWithUnits;
                sb.AppendLine($"  {component.componentTemplate.testComponentName}: {flag}");
            }
        }
        sb.AppendLine();
    }

    private void AppendImaging(StringBuilder sb, PatientController patient)
    {
        var imagingResults = _imagingResults.GetResultsFor(patient);
        if (imagingResults == null || imagingResults.Count == 0) return;
        sb.AppendLine("<b><u>IMAGING</u></b>");
        foreach (var img in imagingResults)
        {
            string flag = img.isAbnormal ? " <color=red>[ABNORMAL]</color>" : " [Normal]";
            sb.AppendLine($"<b>{img.requestTemplate.requestName}</b>{flag}");
            sb.AppendLine($"  {img.radiologyReport}");
        }
        sb.AppendLine();
    }

    private void AppendAssessment(StringBuilder sb, PlayerDiagnosisLogic diagnosisLogic)
    {
        sb.AppendLine("<b><u>ASSESSMENT</u></b>");
        if (diagnosisLogic != null && diagnosisLogic.activeDifferentials.Count > 0)
        {
            foreach (var w in diagnosisLogic.activeDifferentials)
            {
                if (w?.data == null) continue;
                sb.AppendLine($"• {w.data.diagnosisName}");
                foreach (var reason in w.reasons)
                    sb.AppendLine($"    [{(reason.isPositiveFinding ? "+" : "−")}] {reason.findingText}");
            }
        }
        else sb.AppendLine("No working differential recorded yet.");
    }

    public string BuildHistory(PatientController patient)
    {
        var record = _tabletHistory.GetOrCreateRecord(patient);
        if (record == null) return "No history taken yet.";
        var sb = new StringBuilder();
        sb.AppendLine("<b>Important Positives</b>");
        foreach (var e in record.importantPositives) sb.AppendLine(e.answerText);
        sb.AppendLine("\n<b>Negatives</b>");
        foreach (var e in record.generalFindings) sb.AppendLine(e.answerText);
        return sb.ToString();
    }

    public string BuildExam(PatientController patient)
    {
        var record = _tabletExam.GetOrCreateRecord(patient);
        if (record == null) return "No examination performed yet.";
        var sb = new StringBuilder();
        sb.AppendLine("<b>Important Positives</b>");
        foreach (var e in record.importantPositives) sb.AppendLine($"{e.bodyPart}: {e.findingText}");
        sb.AppendLine("\n<b>Negatives</b>");
        foreach (var e in record.generalFindings) sb.AppendLine($"{e.bodyPart}: {e.findingText}");
        return sb.ToString();
    }

    public string BuildLabs(PatientController patient)
    {
        var labResults = _labResults.GetResultsFor(patient);
        if (labResults == null || labResults.Count == 0) return "No lab results yet.";
        var sb = new StringBuilder();
        foreach (var panelResult in labResults)
        {
            sb.AppendLine($"<b><u>{panelResult.panelTemplate.panelName}</u></b>");
            foreach (var component in panelResult.componentResults)
            {
                string units = component.componentTemplate.units;
                string valueWithUnits = string.IsNullOrEmpty(units) ? component.patientValue : $"{component.patientValue} {units}";
                sb.AppendLine(component.isAbnormal
                    ? $"  {component.componentTemplate.testComponentName}: <color=red>{valueWithUnits} ⚠</color>"
                    : $"  {component.componentTemplate.testComponentName}: {valueWithUnits}");
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }

    public string BuildBedside(PatientController patient, IPlayerBedsideResults bedsideResults)
    {
        var results = bedsideResults?.GetResultsFor(patient);
        if (results == null || results.Count == 0) return "No bedside tests performed yet.";
        var sb = new StringBuilder();
        foreach (var r in results)
        {
            if (r.test != null && r.test.IsPanel)
            {
                bool anyAbnormal = r.componentResults.Exists(c => c.isAbnormal);
                string headerFlag = anyAbnormal ? " <color=red>⚠</color>" : "";
                sb.AppendLine($"<b>{r.test.testName}</b>{headerFlag}");
                foreach (var c in r.componentResults)
                {
                    string name = c.componentTemplate != null ? c.componentTemplate.componentName : "?";
                    string units = c.componentTemplate != null ? c.componentTemplate.units : "";
                    string valueLine = string.IsNullOrEmpty(units) ? c.patientValue : $"{c.patientValue} {units}";
                    sb.AppendLine(c.isAbnormal ? $"  {name}: <color=red>{valueLine} ⚠</color>" : $"  {name}: {valueLine}");
                }
            }
            else
            {
                string flag = r.isAbnormal ? " <color=red>⚠ ABNORMAL</color>" : "";
                sb.AppendLine($"<b>{r.test.testName}</b>{flag}");
                sb.AppendLine($"  {r.patientValue} {r.test.units}");
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}

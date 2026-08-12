using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(PatientController))]
public class PatientVitalsController : MonoBehaviour
{
    [SerializeField] private PatientController patient;

    public int HeartRate { get; private set; }
    public int SystolicBP { get; private set; }
    public int DiastolicBP { get; private set; }
    public float OxygenSaturation { get; private set; }
    public float Temperature { get; private set; }
    public int RespiratoryRate { get; private set; }

    private float stageTimer;
    private readonly List<ActiveVitalEffect> activeEffects = new List<ActiveVitalEffect>();

    private class ActiveVitalEffect
    {
        public VitalModifier modifier;
        public float startTime;
        public bool IsExpired => modifier.durationOfEffect > 0f &&
            Time.time - startTime > modifier.timeToPeakEffect + modifier.durationOfEffect;
    }

    private void Awake()
    {
        if (patient == null) patient = GetComponent<PatientController>();
    }

    private void Update()
    {
        var template = patient.CurrentStage?.template;
        if (template == null) return;

        stageTimer += Time.deltaTime;
        activeEffects.RemoveAll(e => e.IsExpired);

        RecomputeVitals(template);
        CheckStageProgression(template);
    }

    private void RecomputeVitals(DiseaseStageTemplate t)
    {
        int hr = t.heartRate, sbp = t.systolicBP, dbp = t.diastolicBP, rr = t.respiratoryRate;
        float spo2 = t.oxygenSaturation, temp = t.temperature;

        foreach (var e in activeEffects)
        {
            float progress = Mathf.Clamp01(
                e.modifier.timeToPeakEffect <= 0f ? 1f :
                (Time.time - e.startTime) / e.modifier.timeToPeakEffect);
            hr += Mathf.RoundToInt(e.modifier.heartRateChange * progress);
            sbp += Mathf.RoundToInt(e.modifier.systolicBPChange * progress);
            dbp += Mathf.RoundToInt(e.modifier.diastolicBPChange * progress);
            spo2 += e.modifier.oxygenSaturationChange * progress;
            rr += Mathf.RoundToInt(e.modifier.respiratoryRateChange * progress);
        }

        HeartRate = hr + Random.Range(-t.heartRateVariance, t.heartRateVariance + 1);
        SystolicBP = sbp + Random.Range(-t.bpVariance, t.bpVariance + 1);
        DiastolicBP = dbp + Random.Range(-t.bpVariance, t.bpVariance + 1);
        OxygenSaturation = Mathf.Clamp(spo2 + Random.Range(-t.spo2Variance, t.spo2Variance), 0f, 100f);
        Temperature = temp + Random.Range(-t.tempVariance, t.tempVariance);
        RespiratoryRate = rr + Random.Range(-t.rrVariance, t.rrVariance + 1);
    }

    private void CheckStageProgression(DiseaseStageTemplate t)
    {
        if (t.isHealedEndState || t.isFatalEndState) return;

        bool timeUp = stageTimer >= t.durationInSeconds;
        bool vitalHit =
            (t.triggerHeartRateThreshold >= 0 && HeartRate >= t.triggerHeartRateThreshold) ||
            (t.triggerSystolicBPThreshold >= 0 && SystolicBP >= t.triggerSystolicBPThreshold);

        bool advance = t.progressionType switch
        {
            StageProgressionType.TimeOnly => timeUp,
            StageProgressionType.VitalThreshold => vitalHit,
            StageProgressionType.TimeOrVitalThreshold => timeUp || vitalHit,
            _ => false
        };

        if (advance) AdvanceToStage(patient.currentStageIndex + 1);
    }

    public void AdvanceToStage(int index)
    {
        if (patient.condition == null) return;
        index = Mathf.Clamp(index, 0, patient.condition.stages.Count - 1);
        patient.currentStageIndex = index;
        stageTimer = 0f;
        activeEffects.Clear();

        if (patient.condition.stages[index].template.isFatalEndState)
            PatientDeathHandler.Instance?.HandleDeath(patient);
    }

    public void ApplyVitalModifier(VitalModifier modifier)
    {
        activeEffects.Add(new ActiveVitalEffect { modifier = modifier, startTime = Time.time });
    }
}
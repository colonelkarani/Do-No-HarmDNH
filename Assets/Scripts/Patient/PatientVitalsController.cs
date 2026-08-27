using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PatientController))]
public class PatientVitalsController : MonoBehaviour, IServiceConsumer
{
    [SerializeField] private PatientController patient;
    public int HeartRate { get; private set; }
    public int SystolicBP { get; private set; }
    public int DiastolicBP { get; private set; }
    public float OxygenSaturation { get; private set; }
    public float Temperature { get; private set; }
    public int RespiratoryRate { get; private set; }
    public bool InReaction => activeReactionTemplate != null;
    public DiseaseStageTemplate ActiveReactionTemplate => activeReactionTemplate;

    private DiseaseStageTemplate activeReactionTemplate;
    private float reactionTimer;
    private bool diseaseTreatedDuringReaction;
    private float stageTimer;
    private readonly List<ActiveVitalEffect> activeEffects = new List<ActiveVitalEffect>();
    private string activeSustainedBool;

    // Was a static PatientDeathHandler.HandleDeath(...) call - PatientVitalsController
    // lives on the patient prefab, which PatientSpawner already runs through
    // GameBootstrapper.InjectInto() right after Instantiate(), so this gets
    // wired automatically with no extra spawner changes needed.
    private IPatientDeathHandler _deathHandler;
    public void Inject(IGameServices services) => _deathHandler = services.DeathHandler;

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

    private void Start()
    {
        ApplyStageAnimation(InReaction ? activeReactionTemplate : patient.CurrentStage?.template);
    }

    private void Update()
    {
        DiseaseStageTemplate template = InReaction ? activeReactionTemplate : patient.CurrentStage?.template;
        if (template == null) return;
        if (InReaction) reactionTimer += Time.deltaTime;
        else stageTimer += Time.deltaTime;
        activeEffects.RemoveAll(e => e.IsExpired);
        RecomputeVitals(template);
        if (InReaction) CheckReactionProgression(template);
        else CheckStageProgression(template);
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

    private void CheckReactionProgression(DiseaseStageTemplate t)
    {
        bool timeUp = reactionTimer >= t.durationInSeconds;
        bool vitalHit =
            (t.triggerHeartRateThreshold >= 0 && HeartRate >= t.triggerHeartRateThreshold) ||
            (t.triggerSystolicBPThreshold >= 0 && SystolicBP >= t.triggerSystolicBPThreshold);
        bool escalate = t.progressionType switch
        {
            StageProgressionType.TimeOnly => timeUp,
            StageProgressionType.VitalThreshold => vitalHit,
            StageProgressionType.TimeOrVitalThreshold => timeUp || vitalHit,
            _ => false
        };
        if (!escalate) return;
        if (t.isFatalEndState)
            _deathHandler.HandleDeath(patient, DeathCause.UntreatedReaction);
        else
            ResolveReaction(treatedSuccessfully: false);
    }

    public void TriggerReaction(DiseaseStageTemplate reactionTemplate)
    {
        if (reactionTemplate == null) return;
        activeReactionTemplate = reactionTemplate;
        reactionTimer = 0f;
        activeEffects.Clear();
        diseaseTreatedDuringReaction = false;
        ApplyStageAnimation(reactionTemplate);
    }

    public void NotifyDiseaseTreated()
    {
        diseaseTreatedDuringReaction = true;
    }

    public void ResolveReaction(bool treatedSuccessfully)
    {
        if (!InReaction) return;
        ApplyStageAnimation(null);
        activeReactionTemplate = null;
        reactionTimer = 0f;
        activeEffects.Clear();
        if (diseaseTreatedDuringReaction)
        {
        }
        else if (treatedSuccessfully)
        {
            AdvanceToStage(Mathf.Max(0, patient.currentStageIndex - 1));
        }
        else
            AdvanceToStage(patient.currentStageIndex + 1, DeathCause.UntreatedReaction);
        diseaseTreatedDuringReaction = false;
    }

    public void AdvanceToStage(int index, DeathCause deathCause = DeathCause.NaturalProgression, PlayerController actingPlayer = null)
    {
        if (patient.condition == null) return;
        index = Mathf.Clamp(index, 0, patient.condition.stages.Count - 1);
        patient.currentStageIndex = index;
        stageTimer = 0f;
        activeEffects.Clear();
        ApplyStageAnimation(patient.condition.stages[index].template);
        if (patient.condition.stages[index].template.isFatalEndState)
            _deathHandler.HandleDeath(patient, deathCause, actingPlayer);
    }

    public void ApplyVitalModifier(VitalModifier modifier)
    {
        activeEffects.Add(new ActiveVitalEffect { modifier = modifier, startTime = Time.time });
    }

    private void ApplyStageAnimation(DiseaseStageTemplate template)
    {
        if (!string.IsNullOrEmpty(activeSustainedBool) && activeSustainedBool != template?.sustainedAnimationBool)
            patient.SetStageSustainedAnimation(activeSustainedBool, false);
        if (template == null) { activeSustainedBool = null; return; }
        if (!string.IsNullOrEmpty(template.entryAnimationTrigger))
            patient.PlayStageEntryAnimation(template.entryAnimationTrigger);
        if (!string.IsNullOrEmpty(template.sustainedAnimationBool))
            patient.SetStageSustainedAnimation(template.sustainedAnimationBool, true);
        activeSustainedBool = template.sustainedAnimationBool;
    }
}

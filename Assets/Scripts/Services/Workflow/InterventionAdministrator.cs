using UnityEngine;

public interface IInterventionAdministrator
{
    InterventionAdministrator.AdministrationResult TryAdminister(
        PatientController patient, InterventionData intervention,
        PlayerInventory inventory, DrugInteractionRuleDatabase interactionDb);
}

public class InterventionAdministrator : IInterventionAdministrator
{
    public struct AdministrationResult
    {
        public bool succeeded;
        public string message;
        public AdverseEffect triggeredAdverseEffect;
    }

    private readonly IWarningPresenter _warnings;
    private readonly IPlayerInterventionHistory _history;
    private readonly ISafetyPreconditionChecker _safetyChecker;

    public InterventionAdministrator(IWarningPresenter warnings, IPlayerInterventionHistory history, ISafetyPreconditionChecker safetyChecker)
    {
        _warnings = warnings;
        _history = history;
        _safetyChecker = safetyChecker;
    }

    public AdministrationResult TryAdminister(
        PatientController patient,
        InterventionData intervention,
        PlayerInventory inventory,
        DrugInteractionRuleDatabase interactionDb)
    {
        var actingPlayer = inventory.GetComponent<PlayerController>();
        var kitCheck = KitRequirementChecker.Check(intervention.proceduralKitRequirements, inventory);
        if (!kitCheck.canProceed)
        {
            _warnings.ShowWarning("Missing required item for this intervention.");
            return Fail("Missing kit items.");
        }

        InventorySlot primarySlot = null;
        if (intervention.requiresPrimaryItem)
        {
            primarySlot = inventory.items.Find(s => s.data == intervention.primaryItem);
            if (primarySlot == null)
            {
                _warnings.ShowWarning($"You need {intervention.primaryItem?.itemName ?? "the required item"} for this.");
                return Fail("Missing primary item.");
            }
        }

        var vitalsController = patient.GetComponent<PatientVitalsController>();
        if (vitalsController == null) return Fail("Patient vitals not initialized.");

        bool isAllergic = patient.profile != null &&
            intervention.containsAllergens.Exists(a => patient.profile.knownAllergies.Contains(a));

        bool isOverdose = intervention.maxSafeDosesInSystem > 0 &&
            _history.CountActiveDoses(patient, intervention) >= intervention.maxSafeDosesInSystem;

        DrugInteractionRule interactionHit = null;
        var activeDrugs = _history.GetActiveDrugs(patient);
        foreach (var active in activeDrugs)
        {
            var rule = interactionDb.FindRule(active, intervention);
            if (rule != null) { interactionHit = rule; break; }
        }

        var precondCheck = _safetyChecker.Check(intervention.safetyPreconditions, patient);
        LabSafetyPrecondition violatedPrecond = precondCheck.violated.Count > 0 ? precondCheck.violated[0] : null;

        var stageLookup = FindStageIntervention(patient, vitalsController, intervention);
        AdverseEffect fired = null;
        DeathCause deathCause = DeathCause.WrongTreatment;

        if (!stageLookup.isReactionStage)
        {
            if (isAllergic) { fired = intervention.allergicReactionEffect; deathCause = DeathCause.AllergicReaction; }
            else if (isOverdose) { fired = intervention.overdoseEffect; deathCause = DeathCause.Overdose; }
            else if (interactionHit != null) { fired = interactionHit.interactionEffect; deathCause = DeathCause.DrugInteraction; }
            else if (violatedPrecond != null) { fired = violatedPrecond.effectIfViolated; deathCause = DeathCause.MissedSafetyPrecondition; }
            else if (stageLookup.foundInCurrentStage && stageLookup.rule.adverseTrigger == AdverseTrigger.Always)
                fired = stageLookup.rule.specificEffectToTrigger;
            else if (stageLookup.foundInOtherStage &&
                (stageLookup.rule.adverseTrigger == AdverseTrigger.IfWrongStage || stageLookup.rule.adverseTrigger == AdverseTrigger.Always))
                fired = stageLookup.rule.specificEffectToTrigger;
            else if (!stageLookup.foundInCurrentStage && !stageLookup.foundInOtherStage)
                fired = intervention.inappropriateUseEffect;
        }

        _history.LogAdministration(patient, intervention, patient.currentStageIndex);

        foreach (var modifier in intervention.vitalModifiers)
            vitalsController.ApplyVitalModifier(modifier);

        if (fired != null)
        {
            var stats = inventory.GetComponent<PlayerStats>();
            stats?.ApplyPenalty(fired.reputationPenalty, fired.burnoutIncrease);

            if (fired.reactionStageTemplate != null)
            {
                vitalsController.TriggerReaction(fired.reactionStageTemplate);
                _warnings.ShowWarning($"Adverse reaction: {fired.effectName}");
                MarkKitItemsUsed(intervention, inventory, primarySlot);
                return new AdministrationResult { succeeded = true, message = fired.clinicalDescription, triggeredAdverseEffect = fired };
            }

            if (fired.isFatal)
            {
                int fatalIndex = patient.condition.stages.FindIndex(s => s.template.isFatalEndState);
                if (fatalIndex >= 0) vitalsController.AdvanceToStage(fatalIndex, deathCause, actingPlayer);
                _warnings.ShowWarning($"Adverse reaction: {fired.effectName}");
                return new AdministrationResult { succeeded = true, message = fired.clinicalDescription, triggeredAdverseEffect = fired };
            }
        }

        if (stageLookup.foundInCurrentStage)
            ApplyOutcome(patient, vitalsController, stageLookup.rule, stageLookup.isReactionStage, actingPlayer);

        MarkKitItemsUsed(intervention, inventory, primarySlot);
        _warnings.ShowWarning(fired != null ? $"Adverse reaction: {fired.effectName}" : $"{intervention.interventionName} completed.");
        return new AdministrationResult { succeeded = true, message = "OK", triggeredAdverseEffect = fired };
    }

    private struct StageInterventionLookup
    {
        public bool foundInCurrentStage;
        public bool foundInOtherStage;
        public bool isReactionStage;
        public StageIntervention rule;
    }

    private static StageInterventionLookup FindStageIntervention(
        PatientController patient, PatientVitalsController vitals, InterventionData intervention)
    {
        if (vitals.InReaction)
        {
            var reactionMatch = vitals.ActiveReactionTemplate.availableInterventions.Find(si => si.intervention == intervention);
            if (reactionMatch != null)
                return new StageInterventionLookup { foundInCurrentStage = true, isReactionStage = true, rule = reactionMatch };
        }
        var current = patient.CurrentStage?.template.availableInterventions.Find(si => si.intervention == intervention);
        if (current != null) return new StageInterventionLookup { foundInCurrentStage = true, rule = current };

        if (patient.condition != null)
        {
            for (int i = 0; i < patient.condition.stages.Count; i++)
            {
                if (i == patient.currentStageIndex) continue;
                var match = patient.condition.stages[i].template.availableInterventions.Find(si => si.intervention == intervention);
                if (match != null) return new StageInterventionLookup { foundInOtherStage = true, rule = match };
            }
        }
        return new StageInterventionLookup();
    }

    private static void ApplyOutcome(PatientController patient, PatientVitalsController vitals, StageIntervention rule, bool isReactionStage, PlayerController actingPlayer)
    {
        if (isReactionStage)
        {
            if (rule.outcome == InterventionOutcome.CuresPatient || rule.outcome == InterventionOutcome.HaltsProgression)
                vitals.ResolveReaction(treatedSuccessfully: true);
            return;
        }
        switch (rule.outcome)
        {
            case InterventionOutcome.CuresPatient:
                int healedIndex = patient.condition.stages.FindIndex(s => s.template.isHealedEndState);
                if (healedIndex >= 0) vitals.AdvanceToStage(healedIndex);
                break;
            case InterventionOutcome.HaltsProgression:
                break;
            case InterventionOutcome.WorsensCondition:
                int target = rule.targetStageIndex >= 0 ? rule.targetStageIndex : patient.currentStageIndex + 1;
                vitals.AdvanceToStage(target, DeathCause.WrongTreatment, actingPlayer);
                break;
            case InterventionOutcome.ImprovesCondition:
                int betterTarget = rule.targetStageIndex >= 0 ? rule.targetStageIndex : Mathf.Max(0, patient.currentStageIndex - 1);
                vitals.AdvanceToStage(betterTarget);
                break;
            case InterventionOutcome.NoEffect:
                break;
        }
        if (vitals.InReaction) vitals.NotifyDiseaseTreated();
    }

    private static void MarkKitItemsUsed(InterventionData intervention, PlayerInventory inventory, InventorySlot primarySlot)
    {
        bool sterileBreach = KitRequirementChecker.Check(intervention.proceduralKitRequirements, inventory).hasSafetyIssue;
        foreach (var req in intervention.proceduralKitRequirements)
        {
            var slot = inventory.items.Find(s => s.data == req.item && s.currentState == ItemState.Unused);
            if (slot == null) continue;
            slot.currentState = (sterileBreach && slot.data.requiresSterility) ? ItemState.Contaminated : ItemState.Used;
        }
        if (intervention.requiresPrimaryItem && primarySlot != null)
        {
            if (primarySlot.data.usageType == ItemUsageType.SingleUse)
            {
                primarySlot.currentState = (sterileBreach && primarySlot.data.requiresSterility) ? ItemState.Contaminated : ItemState.Used;
            }
            else
            {
                inventory.RetrieveSpecificItem(primarySlot);
            }
        }
        inventory.NotifyInventoryChanged();
    }

    private static AdministrationResult Fail(string msg) => new AdministrationResult { succeeded = false, message = msg };
}

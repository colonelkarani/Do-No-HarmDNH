using UnityEngine;

public static class InterventionAdministrator
{
    public struct AdministrationResult
    {
        public bool succeeded;
        public string message;
        public AdverseEffect triggeredAdverseEffect;
    }

    public static AdministrationResult TryAdminister(
        PatientController patient,
        InterventionData intervention,
        PlayerInventory inventory,
        DrugInteractionRuleDatabase interactionDb)
    {
        //Incase other players become malicious
        var actingPlayer = inventory.GetComponent<PlayerController>();

        // --- 1. Kit / primary item checks ---
        var kitCheck = KitRequirementChecker.Check(intervention.proceduralKitRequirements, inventory);
        if (!kitCheck.canProceed)
        {
            WarningUI.Instance?.ShowWarning("Missing required item for this intervention.");
            return Fail("Missing kit items.");
        }

        InventorySlot primarySlot = null;
        if (intervention.requiresPrimaryItem)
        {
            primarySlot = inventory.items.Find(s => s.data == intervention.primaryItem);
            if (primarySlot == null)
            {
                WarningUI.Instance?.ShowWarning($"You need {intervention.primaryItem?.itemName ?? "the required item"} for this.");
                return Fail("Missing primary item.");
            }
        }

        var vitalsController = patient.GetComponent<PatientVitalsController>();
        if (vitalsController == null)
            return Fail("Patient vitals not initialized.");

        // --- 2. Allergy & Overdose check ---
        bool isAllergic = patient.profile != null &&
            intervention.containsAllergens.Exists(a => patient.profile.knownAllergies.Contains(a));

        bool isOverdose = intervention.maxSafeDosesInSystem > 0 &&
            PlayerInterventionHistory.Instance.CountActiveDoses(patient, intervention) >= intervention.maxSafeDosesInSystem;


        // --- 3. Drug interaction check ---
        DrugInteractionRule interactionHit = null;
        var activeDrugs = PlayerInterventionHistory.Instance.GetActiveDrugs(patient);
        foreach (var active in activeDrugs)
        {
            var rule = interactionDb.FindRule(active, intervention);
            if (rule != null) { interactionHit = rule; break; }
        }


    // NEW — re-check safety preconditions at the moment of administration, not just at menu-build time.
    var precondCheck = SafetyPreconditionChecker.Check(intervention.safetyPreconditions, patient);
    LabSafetyPrecondition violatedPrecond = precondCheck.violated.Count > 0 ? precondCheck.violated[0] : null;

        // --- 4. Where does this intervention belong? Checks reaction stage FIRST (if one
        //         is active), then current disease stage, then other disease stages. ---
        var stageLookup = FindStageIntervention(patient, vitalsController, intervention);

        // --- 5. Resolve adverse effect (only relevant for interventions NOT already
        //         targeting an active reaction — you can't have an adverse reaction to
        //         the drug that's treating your adverse reaction in this model) ---
        AdverseEffect fired = null;
        DeathCause deathCause = DeathCause.WrongTreatment;

        if (!stageLookup.isReactionStage)
        {
            if (isAllergic)
            {
                fired = intervention.allergicReactionEffect;
                deathCause = DeathCause.AllergicReaction;
            }
            else if (isOverdose)
            {
                fired = intervention.overdoseEffect;
                deathCause = DeathCause.Overdose;
            }
            else if (interactionHit != null)
            {
                fired = interactionHit.interactionEffect;
                deathCause = DeathCause.DrugInteraction;
            }
            else if (violatedPrecond != null)
            {
                fired = violatedPrecond.effectIfViolated;
                deathCause = DeathCause.MissedSafetyPrecondition;
            }
            else if (stageLookup.foundInCurrentStage && stageLookup.rule.adverseTrigger == AdverseTrigger.Always)
                fired = stageLookup.rule.specificEffectToTrigger;
            else if (stageLookup.foundInOtherStage &&
                (stageLookup.rule.adverseTrigger == AdverseTrigger.IfWrongStage || stageLookup.rule.adverseTrigger == AdverseTrigger.Always))
                fired = stageLookup.rule.specificEffectToTrigger;
            else if (!stageLookup.foundInCurrentStage && !stageLookup.foundInOtherStage)
                fired = intervention.inappropriateUseEffect;
        }

        // --- 6. Log administration before effects apply, so interaction windows start now ---
        PlayerInterventionHistory.Instance.LogAdministration(patient, intervention, patient.currentStageIndex);

        // --- 7. Apply this intervention's own physiological effects regardless of outcome ---
        foreach (var modifier in intervention.vitalModifiers)
            vitalsController.ApplyVitalModifier(modifier);

        // --- 8. Adverse effect resolution ---
        if (fired != null)
        {
            var stats = inventory.GetComponent<PlayerStats>();
            stats?.ApplyPenalty(fired.reputationPenalty, fired.burnoutIncrease);

            if (fired.reactionStageTemplate != null)
            {
                vitalsController.TriggerReaction(fired.reactionStageTemplate);
                WarningUI.Instance?.ShowWarning($"Adverse reaction: {fired.effectName}");
                MarkKitItemsUsed(intervention, inventory, primarySlot);
                return new AdministrationResult { succeeded = true, message = fired.clinicalDescription, triggeredAdverseEffect = fired };
            }

            if (fired.isFatal)
            {
                int fatalIndex = patient.condition.stages.FindIndex(s => s.template.isFatalEndState);
                if (fatalIndex >= 0) vitalsController.AdvanceToStage(fatalIndex, deathCause, actingPlayer);
                WarningUI.Instance?.ShowWarning($"Adverse reaction: {fired.effectName}");
                return new AdministrationResult { succeeded = true, message = fired.clinicalDescription, triggeredAdverseEffect = fired };
            }
        }

        // --- 9. Apply the intervention's intended outcome (reaction-targeted or disease-targeted) ---
        if (stageLookup.foundInCurrentStage)
            ApplyOutcome(patient, vitalsController, stageLookup.rule, stageLookup.isReactionStage, actingPlayer);

        // --- 10. Consume kit items / primary item ---
        MarkKitItemsUsed(intervention, inventory, primarySlot);

        WarningUI.Instance?.ShowWarning(fired != null
            ? $"Adverse reaction: {fired.effectName}"
            : $"{intervention.interventionName} completed.");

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
        // Priority 1: the active reaction's own playbook (e.g. Epinephrine for Anaphylaxis)
        if (vitals.InReaction)
        {
            var reactionMatch = vitals.ActiveReactionTemplate.availableInterventions
                .Find(si => si.intervention == intervention);
            if (reactionMatch != null)
                return new StageInterventionLookup { foundInCurrentStage = true, isReactionStage = true, rule = reactionMatch };
        }

        // Priority 2: the disease's CURRENT stage — reachable even mid-reaction, since the
        // disease keeps existing underneath whatever crisis is playing out on top of it.
        var current = patient.CurrentStage?.template.availableInterventions.Find(si => si.intervention == intervention);
        if (current != null) return new StageInterventionLookup { foundInCurrentStage = true, rule = current };

        // Priority 3: some OTHER stage of the same disease (wrong-stage detection)
        if (patient.condition != null)
        {
            for (int i = 0; i < patient.condition.stages.Count; i++)
            {
                if (i == patient.currentStageIndex) continue;
                var match = patient.condition.stages[i].template.availableInterventions.Find(si => si.intervention == intervention);
                if (match != null) return new StageInterventionLookup { foundInOtherStage = true, rule = match };
            }
        }

        return new StageInterventionLookup(); // not indicated anywhere
    }

    private static void ApplyOutcome(PatientController patient, PatientVitalsController vitals, StageIntervention rule, bool isReactionStage, PlayerController actingPlayer)
    {
        if (isReactionStage)
        {
            // Successfully treating the reaction resolves it. Worsen/NoEffect during a
            // reaction are deliberately left to the reaction's own timer/threshold rather
            // than chaining into a second reaction template.
            if (rule.outcome == InterventionOutcome.CuresPatient || rule.outcome == InterventionOutcome.HaltsProgression)
                vitals.ResolveReaction(treatedSuccessfully: true);
            return;
        }

        // Disease-targeted outcome — applies immediately, live, even mid-reaction.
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

        if (vitals.InReaction)
            vitals.NotifyDiseaseTreated(); // suppresses the automatic setback/neglect adjustment when the reaction later resolves
    }

  private static void MarkKitItemsUsed(InterventionData intervention, PlayerInventory inventory, InventorySlot primarySlot)
    {
        bool sterileBreach = KitRequirementChecker.Check(intervention.proceduralKitRequirements, inventory).hasSafetyIssue;

        foreach (var req in intervention.proceduralKitRequirements)
        {
            var slot = inventory.items.Find(s => s.data == req.item && s.currentState == ItemState.Unused);
            if (slot == null) continue;

            slot.currentState = (sterileBreach && slot.data.requiresSterility)
                ? ItemState.Contaminated
                : ItemState.Used;
        }

        if (intervention.requiresPrimaryItem && primarySlot != null)
        {
            if (primarySlot.data.usageType == ItemUsageType.SingleUse)
            {
                primarySlot.currentState = (sterileBreach && primarySlot.data.requiresSterility)
                    ? ItemState.Contaminated
                    : ItemState.Used;
            }
            else
            {
                inventory.RetrieveSpecificItem(primarySlot); // multi-use tools stay in the world as before
            }
        }
        inventory.NotifyInventoryChanged();
    }
    private static AdministrationResult Fail(string msg) => new AdministrationResult { succeeded = false, message = msg };
}
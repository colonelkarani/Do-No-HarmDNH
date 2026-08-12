// =========================================================================
// FILE: InterventionExecutor.cs
// PURPOSE: The central safety checkpoint for administering any intervention.
//          Mirrors LabSampleCollector's role — static method, runs through
//          checks in order, returns a result enum.
//
// EXECUTION ORDER (matches real clinical workflow):
//   1. Kit check        — do you have the right equipment?
//   2. Primary item     — do you have the actual drug?
//   3. Allergy check    — will this kill the patient? (HARD block)
//   4. Interaction check — will this combine dangerously with what's already in their system? (HARD block for MVP)
//   5. Redose check     — are you spam-clicking? (HARD block)
//   6. Resolve outcome  — does this drug affect the disease stage?
//   7. Apply vitals     — pharmacology happens regardless of diagnosis
//   8. Consume & log    — remove items, record what was given
//
// IMPORTANT DESIGN DECISIONS:
//   - Steps 1-5 are GATES. If any fails, NOTHING happens — no vitals change,
//     no items consumed, no log entry. The drug was never given.
//   - Step 7 (vitals) runs even if the drug was "wrong" for this condition.
//     This is intentional. Epinephrine raises HR whether or not the patient
//     has anaphylaxis. The game must reflect this.
//   - If an intervention has no matching StageIntervention (not in the current
//     stage's availableInterventions list), it's still given — it just has
//     no effect on disease progression. Symptoms may still change via vitals.
//   - Allergy is a hard block with no override. In real life, there are
//     rare desensitization protocols, but that's far beyond MVP scope.
//   - Interaction is a hard block for MVP. Future: add "administer anyway"
//     option with escalated consequences (reputation penalty, documented warning).
// =========================================================================

using UnityEngine;
using System.Collections.Generic;

public static class InterventionExecutor
{
    /// <summary>
    /// Why the intervention was blocked, or Success if it went through.
    /// The caller uses this to decide what UI feedback to show.
    /// </summary>
    public enum ExecutionResult
    {
        Success,            // All checks passed, drug administered
        MissingKit,         // Missing a RequiredToProceed kit item
        MissingPrimaryItem, // Don't have the drug/procedure item itself
        AllergyBlock,       // Patient is allergic to something in this drug
        InteractionBlock,   // Dangerous interaction with home meds or previously given drugs
        TooSoon             // Redose interval hasn't elapsed yet
    }

    /// <summary>
    /// Primary entry point. Call this from the UI when the player clicks "Administer."
    /// Returns the result — caller handles UI feedback.
    /// </summary>
    /// <param name="patient">The patient this is being given to.</param>
    /// <param name="intervention">The drug/procedure from the global database.</param>
    /// <param name="inventory">Player's current inventory.</param>
    /// <param name="interactionDatabase">The global drug interaction rule collection. Can be null — interactions just won't be checked.</param>
    public static ExecutionResult TryAdminister(
        PatientController patient,
        InterventionData intervention,
        PlayerInventory inventory,
        DrugInteractionDatabase interactionDatabase)
    {
        // ─── NULL GUARDS ───
        if (patient == null || intervention == null || inventory == null)
        {
            Debug.LogError("[InterventionExecutor] TryAdminister called with null parameter.");
            return ExecutionResult.MissingPrimaryItem;
        }

        // ═══════════════════════════════════════════
        // GATE 1: KIT CHECK
        // Reuses KitRequirementChecker — identical to labs.
        // Checks all RequiredToProceed items. SafetyRequired and
        // BestPractice items are NOT gates — they're tracked for scoring.
        // ═══════════════════════════════════════════
        var kitCheck = KitRequirementChecker.Check(intervention.proceduralKitRequirements, inventory);
        if (!kitCheck.canProceed)
        {
            string missingNames = string.Join(", ", kitCheck.missingRequired.ConvertAll(i => i?.itemName ?? "???"));
            WarningUI.Instance?.ShowWarning($"Missing required item: {missingNames}");
            return ExecutionResult.MissingKit;
        }

        // Track safety issues for future scoring integration
        // (not a gate — the procedure can still happen)
        // if (kitCheck.hasSafetyIssue) { /* TODO: mark safety violation for end-of-case scoring */ }

        // ═══════════════════════════════════════════
        // GATE 2: PRIMARY ITEM CHECK
        // The drug vial, the surgical tool — the thing that IS the intervention.
        // This is separate from kit items. Kit items are the SUPPORT equipment.
        // ═══════════════════════════════════════════
        bool hasPrimaryItem = inventory.items.Exists(s => s.data == intervention.primaryItem);
        if (!hasPrimaryItem)
        {
            string name = intervention.primaryItem != null ? intervention.primaryItem.itemName : "unknown item";
            WarningUI.Instance?.ShowWarning($"You don't have {name}.");
            return ExecutionResult.MissingPrimaryItem;
        }

        // ═══════════════════════════════════════════
        // GATE 3: ALLERGY CHECK
        // Hard block. No override. If the patient's knownAllergies enum list
        // contains any tag from the drug's containsAllergens enum list, block.
        // Enum comparison — exact match, no string fuzziness possible.
        // ═══════════════════════════════════════════
        if (patient.profile != null && intervention.containsAllergens.Count > 0)
        {
            foreach (var allergen in intervention.containsAllergens)
            {
                if (patient.profile.knownAllergies.Contains(allergen))
                {
                    WarningUI.Instance?.ShowWarning($"ALLERGY ALERT: Patient is allergic to {allergen}! Administration blocked.");
                    return ExecutionResult.AllergyBlock;
                }
            }
        }

        // ═══════════════════════════════════════════
        // GATE 4: DRUG INTERACTION CHECK
        // Builds a list of "already in system" drugs from TWO sources:
        //   a) Patient's home medications (they arrived on these)
        //   b) Everything already administered this case (from PlayerInterventionLog)
        // Then checks every rule in the interaction database.
        //
        // NOTE: We do NOT apply the adverse effect here. The drug was BLOCKED —
        // the interaction never occurred. The warning IS the consequence.
        // Future: add reputation penalty for attempting a dangerous interaction.
        // ═══════════════════════════════════════════
        if (interactionDatabase != null && interactionDatabase.allRules.Count > 0)
        {
            List<InterventionData> alreadyInSystem = new List<InterventionData>();

            // Source A: Home medications
            if (patient.profile != null)
            {
                foreach (var home in patient.profile.currentHomeMedications)
                {
                    if (home.medication != null)
                        alreadyInSystem.Add(home.medication);
                }
            }

            // Source B: Previously administered this case
            var history = PlayerInterventionLog.Instance?.GetHistory(patient);
            if (history != null)
            {
                foreach (var given in history)
                {
                    if (given.intervention != null)
                        alreadyInSystem.Add(given.intervention);
                }
            }

            // Check each rule
            foreach (var rule in interactionDatabase.allRules)
            {
                if (rule == null) continue;
                if (rule.drugAlreadyInSystem == null) continue; // Malformed rule — skip

                // Does this rule match? "Patient already has X, and we're trying to give Y"
                bool isMatch = alreadyInSystem.Contains(rule.drugAlreadyInSystem)
                            && rule.newlyAdministeredDrug == intervention;

                if (isMatch)
                {
                    WarningUI.Instance?.ShowWarning($"INTERACTION RISK: {rule.clinicalExplanation}");
                    return ExecutionResult.InteractionBlock;
                }
            }
        }

        // ═══════════════════════════════════════════
        // GATE 5: REDOSE TIMING CHECK
        // Prevents spam-clicking fast-acting drugs like GTN or epinephrine.
        // minRedoseIntervalSeconds = 0 means no limit (e.g., counseling).
        // ═══════════════════════════════════════════
        if (intervention.minRedoseIntervalSeconds > 0f)
        {
            float? sinceLast = PlayerInterventionLog.Instance?.TimeSinceLastGiven(patient, intervention);
            if (sinceLast.HasValue && sinceLast.Value < intervention.minRedoseIntervalSeconds)
            {
                float waitRemaining = intervention.minRedoseIntervalSeconds - sinceLast.Value;
                WarningUI.Instance?.ShowWarning($"Too soon to redose. Wait {waitRemaining:F0} seconds.");
                return ExecutionResult.TooSoon;
            }
        }

        // ═══════════════════════════════════════════
        // ALL GATES PASSED — ADMINISTER THE INTERVENTION
        // Everything below this line ONLY runs if the drug is actually given.
        // ═══════════════════════════════════════════

        // ─── STEP 6: RESOLVE CLINICAL OUTCOME ───
        // Look for a matching StageIntervention in the current stage.
        // If found: apply outcome (stage transition, adverse trigger roll).
        // If NOT found: drug is still given, just no effect on disease progression.
        //   This is the "giving random drugs" case — vitals still change.
        DiseaseStage stage = patient.CurrentStage;
        StageIntervention matched = null;

        if (stage != null && stage.availableInterventions != null)
        {
            matched = stage.availableInterventions.Find(si => si.intervention == intervention);
        }

        if (matched != null)
        {
            ResolveOutcome(patient, matched, intervention);
        }

        // ─── STEP 7: APPLY PHYSIOLOGICAL EFFECT ───
        // This runs REGARDLESS of whether the drug was "correct."
        // Pharmacology doesn't care about your diagnosis.
        // Giving epinephrine raises HR even if the patient doesn't have anaphylaxis.
        PatientVitalsController vitals = patient.GetComponent<PatientVitalsController>();
        vitals?.ApplyModifiers(intervention.vitalModifiers);

        // ─── STEP 8: CONSUME ITEMS & LOG ───
        ConsumePrimaryAndKit(intervention, inventory);
        PlayerInterventionLog.Instance?.RecordGiven(patient, intervention);

        WarningUI.Instance?.ShowWarning($"{intervention.interventionName} administered.");

        return ExecutionResult.Success;
    }

    // ─────────────────────────────────────────────────
    // PRIVATE: Resolve clinical outcome
    // ─────────────────────────────────────────────────

    private static void ResolveOutcome(PatientController patient, StageIntervention matched, InterventionData intervention)
    {
        // --- Adverse trigger roll ---
        // Determines whether to fire an adverse effect based on the trigger type
        // and the outcome of the intervention.
        bool triggerAdverse = matched.adverseTrigger switch
        {
            AdverseTrigger.Always => true,
            AdverseTrigger.Never => false,
            // "IfUnnecessary" = the drug didn't help the disease (SymptomaticOnly)
            // but wasn't actively harmful. Example: giving paracetamol for appendicitis —
            // it helps pain but doesn't treat the underlying condition.
            AdverseTrigger.IfUnnecessary => matched.outcome == InterventionOutcome.SymptomaticOnly,
            // "IfWrongStage" = the drug actively made things worse.
            // Example: giving steroids too early in an infection.
            AdverseTrigger.IfWrongStage => matched.outcome == InterventionOutcome.WorsensCondition,
            _ => false
        };

        if (triggerAdverse)
        {
            // Validate the index before accessing the list
            if (matched.adverseEffectIndex >= 0
                && matched.adverseEffectIndex < intervention.possibleAdverseEffects.Count)
            {
                AdverseEffect effect = intervention.possibleAdverseEffects[matched.adverseEffectIndex];
                ApplyAdverseEffect(patient, effect);
            }
            else if (matched.adverseEffectIndex >= 0)
            {
                // Index is out of bounds — this is a content authoring error, not a runtime bug
                Debug.LogError(
                    $"[InterventionExecutor] StageIntervention for '{intervention.interventionName}' " +
                    $"has adverseEffectIndex={matched.adverseEffectIndex} but the drug only has " +
                    $"{intervention.possibleAdverseEffects.Count} adverse effects. Fix the stage data.");
            }
        }

        // --- Stage progression ---
        // TODO: This should route through a PatientController.TransitionToStage(int) method
        // that handles: vitals baseline update, stage change notifications, animations, etc.
        // Direct field access works but creates coupling. Defer until PatientController has
        // proper stage transition logic.
        switch (matched.outcome)
        {
            case InterventionOutcome.CuresPatient:
            case InterventionOutcome.HaltsProgression:
            {
                int target = matched.targetStageIndex >= 0
                    ? matched.targetStageIndex
                    : patient.currentStageIndex + 1;

                if (target >= 0 && target < patient.condition.stages.Count)
                {
                    patient.currentStageIndex = target;
                    // TODO: PatientVitalsController.SetBaseline(patient.condition.stages[target])
                    // should be called here via PatientController
                }
                break;
            }

            case InterventionOutcome.WorsensCondition:
            {
                int target = matched.targetStageIndex >= 0
                    ? matched.targetStageIndex
                    : patient.currentStageIndex; // Stay on same stage by default

                if (target >= 0 && target < patient.condition.stages.Count)
                {
                    patient.currentStageIndex = target;
                }
                break;
            }

            case InterventionOutcome.SymptomaticOnly:
                // No stage change — vitals already handled by ApplyModifiers
                break;
        }
    }

    // ─────────────────────────────────────────────────
    // PRIVATE: Apply adverse effect consequences
    // ─────────────────────────────────────────────────

    private static void ApplyAdverseEffect(PatientController patient, AdverseEffect effect)
    {
        if (effect == null) return;

        WarningUI.Instance?.ShowWarning($"Adverse effect: {effect.effectName} — {effect.clinicalDescription}");

        // TODO: Wire into reputation system
        // if (ReputationManager.Instance != null)
        //     ReputationManager.Instance.Change(effect.reputationPenalty);

        // TODO: Wire into burnout system
        // if (BurnoutManager.Instance != null)
        //     BurnoutManager.Instance.Change(effect.burnoutIncrease);

        if (effect.isFatal)
        {
            Debug.LogWarning($"[InterventionExecutor] {patient.name} has died from {effect.effectName}.");
            // TODO: Trigger patient death state
            // - Disable all interaction hotspots
            // - Play code blue audio/animation
            // - Show death notification UI
            // - End case or switch to post-death scoring
        }
    }

    // ─────────────────────────────────────────────────
    // PRIVATE: Consume primary item and mark kit items as Used
    // ─────────────────────────────────────────────────

    private static void ConsumePrimaryAndKit(InterventionData intervention, PlayerInventory inventory)
    {
        // Consume (remove) the primary item — it's gone after use
        // (e.g., a single-use syringe, a pill from a blister pack)
        var primarySlot = inventory.items.Find(s => s.data == intervention.primaryItem);
        if (primarySlot != null)
        {
            inventory.RetrieveSpecificItem(primarySlot);
        }

        // Mark RequiredToProceed kit items as Used (but NOT consumed)
        // Gloves become "used," swabs become "used," but they stay in inventory
        // until the player disposes of them.
        // We skip the primary item here because it was already retrieved above.
        foreach (var req in intervention.proceduralKitRequirements)
        {
            if (req.requirementType != KitRequirementType.RequiredToProceed) continue;
            if (req.item == null) continue;
            if (req.item == intervention.primaryItem) continue; // Already consumed

            var slot = inventory.items.Find(s =>
                s.data == req.item &&
                s.currentState == ItemState.Unused);

            if (slot != null)
            {
                slot.currentState = ItemState.Used;
            }
        }

        inventory.NotifyInventoryChanged();
    }
}
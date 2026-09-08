# Do No Harm — Design & Technical Reference

*A third-person medical hospital simulation/strategy game. Built in Unity. PC-first, mobile later.*

---

## 1. Vision

You play a junior doctor inside a single hospital environment, working real patient cases from first contact to discharge (or death). The game is built for a medically-literate audience — medical students, nurses, doctors — who want the *texture* of real clinical reasoning (history-taking, examination, targeted investigations, safe prescribing) wrapped in something that feels like a game rather than a study tool. It should be genuinely fun under time and resource pressure, not just a serious simulator with jokes removed.

## 2. Design Pillars

- **Systemic Scarcity** — you rarely have everything you need instantly. Items live in a cupboard, samples need to be physically carried to a machine, machines need to be pushed to a bedside. Friction is deliberate.
- **Weight of Choice** — every action has a consequence tracked through Reputation and Burnout. Wrong treatment, missed allergy, overdose, or a treated-but-untreated adverse reaction all cost you differently (see §9.3).
- **Cognitive Fatigue Simulation** — burnout should eventually degrade the player's own effectiveness, not just be a number (currently tracked but not yet feeding back into gameplay — see §13).
- **Earned Progression** — competence comes from the player's own clinical reasoning, not from the game solving cases for them. (This is a hard constraint — see §8.5, no auto-diagnosis engine.)
- **Real Medical Knowledge** — differentials, interventions, drug interactions, and safety preconditions should hold up to scrutiny from an actual clinician.

## 3. Platform & Audience

- Primary: PC, third-person, Unity Input System, Cinemachine.
- Secondary (later): mobile port — not yet a design constraint on current systems, but worth keeping UI flows list-based and touch-friendly (already true — the `SelectableListScreen`/`AnswerableListScreen` pattern maps cleanly to touch).
- Audience: medical students and professionals first; general players second.

## 4. Core Gameplay Loop

1. A patient is spawned (`PatientSpawner`) and routed to a `HospitalStation` (waiting room, bed, chair).
2. Player interacts with the patient (`PatientInteract`) to open the action menu (`PatientActionFlow`).
3. Player takes history, examines, orders bedside tests, draws samples, orders imaging, administers interventions — in whatever order and combination they choose.
4. Findings accumulate on the patient's tablet chart (`PlayerTabletHistory`, `PlayerTabletExam`, lab/imaging/bedside result stores).
5. Disease progresses in real time via `DiseaseStageTemplate` stages, driven by `PatientVitalsController` — time-based, vital-threshold-based, or both.
6. Player forms a working differential list manually, administers treatment, and either submits a diagnosis / discharges, or the patient dies from natural progression, wrong treatment, allergy, overdose, drug interaction, missed safety precondition, or an untreated adverse reaction.
7. Case closes (`CaseLifecycle.CloseCase`), all per-patient records are cleared, reputation/burnout adjust, next patient spawns.

## 5. Architecture Overview

### 5.1 Service Locator + Manual DI

`GameBootstrapper` builds one `GameServices` instance at scene `Awake()` and injects it into every `IServiceConsumer` in the scene via `FindObjectsByType`. Spawned prefabs (patients) get injected separately via `GameBootstrapper.InjectInto(spawnedRoot, services)`.

`IGameServices` exposes: `Warnings`, `Processing`, `InputLock`, `Examination`, `ImagingProcessor`, `InterventionProcessor`, `LabOrders`, `LabResults`, `ImagingResults`, `InterventionHistory`, `TabletHistory`, `TabletExam`, `BedsideResults`, `Machines`, `Stations`, `InterventionAdministrator`, `CaseLifecycle`, `DeathHandler`, `DischargeHandler`, `BedsidePerformer`, `SafetyChecker`, `SampleCollector`, `ChartFormatter`.

This is a clean, testable seam — every game system talks to interfaces, not concrete classes. It is also the seam that will need to become a client/server boundary if/when multiplayer happens (see §14).

### 5.2 Data-driven authoring via ScriptableObjects

Nearly everything a case designer touches is a `ScriptableObject` asset, editable through a dedicated in-editor tool (`CaseCreatorWindow`, menu: `DoNoHarm/Case Creator`). See §11 for the authoring pipeline and §12 for known gaps in it.

### 5.3 UI: stack-based navigator + declarative flow builders

`UINavigator` is a simple screen stack (`Push`/`Back`/`Replace`/`CloseAll`) over pre-bound `GameObject` screens implementing `IUIScreen`. Screens are generic — `SelectableListScreen` (simple tappable list) and `AnswerableListScreen` (list where each option resolves to a spoken/chart answer, can branch into follow-up questions, and can be saved as a positive/negative finding).

Flow *content* (what options exist, what happens when tapped) is built by static `*FlowBuilder` classes (`HistoryFlowBuilder`, `ExamFlowBuilder`, `ImagingFlowBuilder`, `InterventionFlowBuilder`, `DifferentialFlowBuilder`, `DrawSampleFlowBuilder`, `BedsideTestFlowBuilder`, `LabMachineFlowBuilder`, `CupboardFlowBuilder`, `StationFlowBuilder`, `PatientActionFlow`) which return a `*Request` object consumed by the generic screen. This keeps UI presentation and clinical logic separate — the same two screen types serve every clinical workflow.

## 6. Player Systems

- **Movement**: Rigidbody-based, camera-relative, sprint, jump-buffered ground jump. State machine (`PlayerStateMachine`): Idle, Moving, Sitting, WashingHands, ExaminingPatient.
- **Interaction**: single closest-`IInteractable`-in-radius model (`PlayerController.UpdateInteractUI`), re-queried every frame, not event-driven.
- **Inventory**: fixed-slot pocket (`PlayerInventory`, default 3 slots), single selected slot at a time, world objects reparented onto an IK hand target for pickup/drop animation (`PlayerIKDrop`, `WorldItem`).
- **Diagnosis tracking**: `PlayerDiagnosisLogic` — a working list of `WorkingDifferential` (a `DifferentialData` + free-text `DifferentialReason` entries the player themself decides to log). This is **entirely player-driven** — nothing in the game auto-populates or auto-removes entries here (see §8.5).
- **Stats**: `PlayerStats` — Reputation (0–100, starts at max) and Burnout (0–100, starts at min), adjusted via `ApplyPenalty`/`ApplyDeathPenalty`.

## 7. Patient Systems

- **`PatientController`**: holds the case data (`PatientCondition`, `PatientProfile`), current stage index, NavMeshAgent-driven station routing, its own state machine (Idle, Moving, Sitting, Sleeping).
- **`PatientVitalsController`**: computes live HR/BP/SpO2/Temp/RR from the current `DiseaseStageTemplate` plus any active `VitalModifier`s from administered interventions, with per-vital variance for realism. Drives stage progression (`StageProgressionType`: TimeOnly / VitalThreshold / TimeOrVitalThreshold) and handles the separate "reaction" sub-state machine for adverse effects (its own vitals/timer, returns to the prior disease stage on resolution, or its own fatal end state if untreated).
- **Examination viewpoints**: hand-authored per-prefab camera anchors (`PatientExamViewpoints`) and click-to-focus hotspots (`ExamHotspot`, `ExamHotspotClickHandler`) driving a dedicated exam Cinemachine camera (`PatientExaminationView`).

## 8. Case Data Model

### 8.1 Identity & background
- `PatientProfile` — demographics, `nurseReport`/`chiefComplaint`, `knownAllergies` (List<`AllergenData`>), `currentHomeMedications` (List<`HomeMedication`>, each an `InterventionData` + regimen string), PMHx, social history (smoker/alcohol/recreational drugs).

### 8.2 Condition & progression
- `PatientCondition` — `trueDiagnoses` (hidden answer key), `caseSpecificDifferentials` (visible pool — **must be a superset of `trueDiagnoses`** or the case is unwinnable), `urgency`, `startingStageIndex`, and an ordered `stages` list (healed → worst/fatal).
- `PatientStage` — wraps a reusable `DiseaseStageTemplate` with this specific patient's authored findings: `historyClues`, `examinationClues`, `labResults`/`panelResults`, `authoredBedsideResults`, `imagingResults`, and a `bedsideNormalRangeKey`.
- `DiseaseStageTemplate` — reusable vitals profile (HR/BP/SpO2/Temp/RR + variance), progression rule, `isHealedEndState`/`isFatalEndState` flags, entry/sustained animation hooks, and `availableInterventions` (List<`StageIntervention`>: which interventions do what at this stage — cure, halt, worsen, improve, no effect — and what `AdverseTrigger` fires an `AdverseEffect` if given here).

### 8.3 Vocabulary (reusable, shared across every case)
| Template | Purpose |
|---|---|
| `AllergenData` / `AllergenDatabase` | Named allergens, cross-referenced **by asset identity** between profiles and interventions |
| `ItemData` | Physical pickup items — sterility, disposal method, used/contaminated visuals, consumable flag |
| `HistoryQuestionTemplate` / `HistoryQuestionDatabase` | Clerking questions, categorized (`HistoryCategory`), with parent/follow-up chaining |
| `ExaminationTemplate` / `ExaminationDatabase` | Exam sites, categorized by `MedicalSystem` + `ExamType` |
| `LabTestTemplate` / `LabTestDatabase`, `LabPanelTemplate` / `LabPanelDatabase` | Individual lab components grouped into orderable panels |
| `SampleCollectionKit` / `SampleCollectionKitDatabase` | What consumables + container types a given sample draw needs |
| `BedsideTestData` / `BedsideTestDatabase` (+ `BedsideComponentTemplate` for panels) | Point-of-care tests — item- or docked-machine-gated, with named/sex-keyed normal ranges and optional image results |
| `ImagingRequestTemplate` / `ImagingRequestDatabase`, `ImagingNormalDatabase` | Orderable studies with fallback normal images/reports per modality+region |
| `InterventionData` / `InterventionDatabase` | Drugs/procedures — route, dosage, kit requirements, allergen list, adverse effects, overdose tracking, drug-active window, safety preconditions, prerequisite interventions, vital modifiers |
| `DrugInteractionRule` / `DrugInteractionRuleDatabase` | Pairwise drug interaction consequences |
| `DifferentialData` / `DifferentialDatabase` | Diagnosis metadata + the "Clinical Reasoning Web" (see §8.4) |

### 8.4 The Clinical Reasoning Web — intended use
`DifferentialData` carries `pathognomonicExamSigns`, `supportingHistoryQuestions`, `redFlagExamRulesOut`, `redFlagHistoryRulesOut`, and `standardInvestigations`. **As of the current codebase, nothing reads any of these at runtime** — they are pure reference data. The design intent (confirmed) is:

- They are **not** to be used to auto-suggest, auto-add, or auto-remove differentials from the player's working list. Diagnosis stays 100% manual.
- They **are** to be used as an answer key for a separate **Workup Completeness** report, computed once at case submission/discharge: for the true diagnosis(es), which of the expected history questions/exam signs/red-flag checks/labs were never actually performed by the player. This is a debrief tool, not a hint system — it should only be revealed after the case ends.
- Two fields need to be **added** to fully cover this: `standardImaging` (List<`ImagingRequestTemplate`>) and `standardBedsideTests` (List<`BedsideTestData`>) — currently only lab panels have an "expected investigations" field.
- Implementation sketch: a new `CaseLifecycle.EvaluateWorkup(PatientController patient)` method, sitting alongside the existing `EvaluateDiagnosis`, using the record stores `CaseLifecycle` already holds (`_tabletHistory`, `_tabletExam`, `_labResults`, `_imagingResults`, `_bedsideResults` — no new service wiring needed). Check `_labResults.GetResultsFor(patient)` for panel completeness rather than `_labOrders.WasOrderedThisStage`, since the latter is stage-scoped and completeness should span the whole encounter.
- Keep it a pure, side-effect-free read/derive function. If you later want missed-red-flag checks to cost reputation, route that through whatever authoritative-mutation path exists at the time (important for multiplayer — see §14) rather than calling `stats.ApplyPenalty` directly from the report screen.

### 8.5 Hard constraint: no auto-diagnosis
`PlayerDiagnosisLogic.AddDifferential`/`RemoveDifferential`/`AddReasonTo` are only ever called from explicit player taps in `DifferentialFlowBuilder`. This must stay true. `AddReasonTo` in particular is currently dead code (built, never called) — leave it unused rather than wiring it to auto-fire from exam/history resolution, unless a future explicit player action ("attach this finding as a reason") calls it.

## 9. Core Workflows

### 9.1 History & Examination
Structurally identical patterns: category/system → question or site list → `AnswerableOption.Resolve()` returns spoken answer + chart note + positive/negative, tablet marks it "asked"/"performed" so it isn't re-triggered, player can optionally flag it as an important positive or negative for the chart. History supports parent/follow-up question chaining (`parentQuestionRequirement`, `requiresPositiveParentAnswer`); Examination does not currently support follow-ups.

### 9.2 Diegetic sample → lab pipeline
Draw sample at bedside (`DrawSampleFlowBuilder` → `LabSampleCollector`, consumes kit consumables, spawns a `SampleInstance` per matching tube in inventory) → carry the physical tube to a `LabMachineStation` → machine offers only panels whose `requiredSampleSource` matches the sample → `RunPanel` builds the final result (authored-if-present, else randomly generated within normal range) → result lands in `PlayerLabResults`, visible on the tablet later.

### 9.3 Interventions & consequences
`InterventionAdministrator.TryAdminister` runs, in order: kit/primary-item check → allergy check (asset-reference match against `PatientProfile.knownAllergies`) → overdose check (`maxSafeDosesInSystem` vs `CountActiveDoses`) → drug interaction check (active drugs vs `DrugInteractionRuleDatabase`) → safety precondition check (lab value threshold) → stage-appropriateness check (`StageIntervention.adverseTrigger`: Always / IfWrongStage / IfUnnecessary / Never). First one that fires wins and determines the `AdverseEffect` (which may push the patient into a dedicated reaction sub-stage, or be instantly fatal). If nothing adverse fires, the stage's authored `InterventionOutcome` (CuresPatient/HaltsProgression/WorsensCondition/ImprovesCondition/NoEffect) applies.

**Critical authoring requirement**: at least one stage must have `isHealedEndState = true` and one `isFatalEndState = true`, or `CuresPatient` outcomes and fatal `AdverseEffect`s silently no-op (`FindIndex` returns -1, guarded by `if (index >= 0)`, so nothing visibly breaks — the patient just never resolves).

### 9.4 Death & discharge
`PatientDeathHandler`/`PatientDischargeHandler` both apply stats penalties (death penalty scaled by `DeathCause`; discharge scored via `EvaluateDiagnosis`), then hand off to `CaseLifecycle.CloseCase`, which clears every per-patient record store and fires `OnCaseClosed` (consumed by `PatientSpawner` to free up the case pool if `avoidDuplicateActiveCases` is set).

## 10. Vitals & UI Presentation
`PatientVitalsDisplay` billboards toward the camera and refreshes once a second (not per-frame) with configurable normal ranges purely for visual green/red flagging — this is cosmetic and independent of the actual clinical safety-precondition logic, which reads raw values, not this display's color thresholds.

## 11. Case Authoring Pipeline (`CaseCreatorWindow`)

Four tabs: **Cases**, **Profiles**, **Vocabulary**, **Validate**.

Recommended authoring order for a new case:
1. **Vocabulary tab** — create every atom the case needs (allergens, items, history questions, exam sites, lab tests → panels, sample kits, bedside tests, imaging requests, interventions, interaction rules, differentials, disease stage templates).
2. **Profiles tab** — author the `PatientProfile`.
3. **Cases tab** — new case, assign `trueDiagnoses`/`caseSpecificDifferentials` (use "Sync Missing" prompt), assign `compatibleModels` (fully-configured patient prefabs with `condition`/`profile` left empty), author each `PatientStage`.
4. **Validate tab** — run it, fix everything flagged.
5. **Scene wiring** (not covered by the tool at all): `PatientSpawner.caseDatabase`; `UIManager`'s eight `global*Database` fields; `ImagingProcessor.normalDatabase`.

### 11.1 Known gaps in the authoring tool (read before every authoring session)
- **The Vocabulary tab creates loose assets — it does not register them into the matching global Database asset.** Creating an `InterventionData` there does not add it to `GlobalInterventionDB.allInterventions`; same for every other vocabulary type against its Global*DB. `RunValidation()` does not check this either. A case can validate perfectly clean and still be functionally empty at runtime because a referenced intervention/question/exam site was never added to the database the UI actually iterates. **Always manually drag new vocabulary assets into their Global*DB list.**
- **Allergen cross-checks are by asset reference, not name.** Reusing the exact same `AllergenData` object in both `PatientProfile.knownAllergies` and `InterventionData.containsAllergens` is mandatory — two separately-created "Penicillin" assets will never match each other.
- **Healed/fatal stage requirement** — see §9.3.

## 12. Audited-but-unused template fields

These exist in the data model, are authorable, but currently have **zero effect** on gameplay logic — worth knowing so you don't spend authoring time on them expecting an effect, or so you remember to wire them up if/when you want the effect:

| Field / Enum | Where authored | Why it's currently inert |
|---|---|---|
| `KitRequirementType.BestPractice` | Any `KitRequirement` list | `KitRequirementChecker.Check` only branches on `RequiredToProceed`/`SafetyRequired` |
| `ItemState.InUse` | (runtime state) | Never assigned anywhere; items only ever move Unused → Used/Contaminated |
| `BedsideTestData.GetRange(BiologicalSex sex)` | — | `BedsideTestPerformer` only calls the string-key overload via `stage.bedsideNormalRangeKey` |
| `ItemCategory` | `ItemData.category` | Set on every item, never queried/filtered on anywhere |
| `ExamCondition`, `ExamAction` | (presumed `ExaminationTemplate` fields) | No animation/gating logic reads either |
| `SampleCollectionMethod` | — | Fully unreferenced anywhere in the codebase |
| `LabDiscipline` | `LabResult.discipline` | Stored, never filtered/grouped on |
| `SampleState.Processing / Processed / Contaminated` | `SampleInstance.currentState` | Only ever set to `Collected`; `LabMachineStation.RunPanel` never advances it |
| `TriageUrgency` | `PatientCondition.urgency` | Shown as a label only; `PatientSpawner.PickCase()` picks uniformly at random, doesn't prioritize Urgent/Critical |
| `DifferentialData`'s reasoning web fields | See §8.4 | Currently pure reference data — intended repurpose documented above |

## 13. Planned / In-Progress Features (not yet built)

- Restructure History module into real clerking categories (HPI, PMH, PSH, DH, Allergy, FH, SH, O&G, ROS) using the existing but currently unused `HistoryCategory` enum values properly.
- Convert UI panels (History System/Question, Exam System/Type/Site, PatientAction) into reusable prefabs.
- First worked example case: Acute MI (Differential + Profile + Condition/Stages + Aspirin/GTN/Oxygen/PCI interventions).
- Talking yes/no head animations (Mixamo-based, planned as a quick win).
- Diegetic camera-based examination with IK hand animations (longer-term — needs Animation Layers/Events work).
- Visual findings (bruising, sweat, blood) via sprite overlays/decals rather than full 3D VFX.
- Workup Completeness scoring system (§8.4) — designed, not yet implemented.
- Burnout actually degrading player capability (currently tracked as a pure number with no gameplay feedback loop — needed to fully realize the "Cognitive Fatigue Simulation" pillar).
- Mobile port (later; UI pattern already reasonably touch-compatible).

## 14. Multiplayer Readiness Assessment

**Bottom line: the data model is a strong foundation for multiplayer; the call pattern is not, and no amount of careful new-feature design elsewhere avoids that separate piece of work.**

What's already in good shape:
- Record stores (`PlayerLabResults`, `PlayerTabletHistory`, `PlayerTabletExam`, `PlayerBedsideResults`, `PlayerImagingResults`, `PlayerInterventionHistory`) are keyed by `PatientController`, i.e. inherently shared/patient-centric data rather than per-player — this is the right shape for a coop game where multiple doctors work the same patient.
- `AdvanceToStage`/`HandleDeath` already accept an explicit `actingPlayer` parameter rather than always trusting a single stored owner — a partial start toward multi-actor attribution.
- `GameServices` as a single authoritative instance maps reasonably well onto a "host owns the one true `GameServices`" model conceptually.

What will need real rework when the time comes:
- **No command/authority boundary anywhere.** Every UI closure (`ListOption.OnSelected`, `AnswerableOption.Resolve`) mutates shared state directly and immediately on whichever machine clicked it. A networked build needs a request → validate-on-authority → replicate-result layer inserted between the flow builders and `GameServices` — this touches nearly every flow builder file, not just one system.
- Nothing currently stops direct local mutation of `GameServices` from any client; that boundary doesn't exist yet because it's never needed to.
- Record dictionaries are plain in-memory `Dictionary<PatientController, ...>` — correct shape, but zero replication mechanism yet.
- `PatientController.assignedPlayer` single-owner attribution needs an actual multiplayer rule decided (blame whoever performed the fatal action vs. shared team reputation) before malpractice scoring makes sense with more than one doctor present.
- State machines (`PatientStateMachine`, `PlayerStateMachine`) tick locally assuming they're the sole source of truth — no interpolation/reconciliation exists.

Practical guidance for now: keep building single-player features exactly as done so far (pure services, explicit `actingPlayer`/`patient` parameters instead of implicit singletons, side-effect-free read methods where possible) — that discipline is what will make the eventual authority-layer insertion tractable. Just don't expect any single feature, however carefully designed, to make the *existing* direct-call UI pattern multiplayer-safe; that's a dedicated architectural pass of its own.

---
*Generated from project discussion — reflects the codebase and design decisions as of this session. Treat §12 and §14 as a living audit: re-check them after any significant refactor.*
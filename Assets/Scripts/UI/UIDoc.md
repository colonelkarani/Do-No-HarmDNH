# Do No Harm — Architecture & Design Notes

*Living document. Last updated: today's session (Intervention system wiring + singleton audit).*

---

## 1. Purpose of this document

This is a snapshot of how the codebase is currently structured, why it's structured that way, and what's known to need attention. It's meant to be read before starting a new work session so decisions stay consistent instead of drifting session to session.

---

## 2. High-level architecture

The game is built around three parallel gameplay loops that all read/write a shared per-patient state:

```
┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│  DIAGNOSE    │     │   ACQUIRE    │     │    TREAT     │
│  loop        │     │   loop       │     │    loop      │
└──────┬───────┘     └──────┬───────┘     └──────┬───────┘
       │                    │                    │
       ▼                    ▼                    ▼
  History / Exam /    Cupboard → Player      Interventions →
  Labs / Imaging  →    Inventory              InterventionAdministrator
  Tablet records                                  │
       │                                          ▼
       └──────────────► PatientCondition ◄── PatientVitalsController
                         + PatientStage           │
                         (per-patient truth)       ▼
                                              Stage advance / death
```

All three loops are entered through **`PatientActionFlow`**, which builds the action menu shown when the player interacts with a patient (`PatientInteract.Interact()` → `UIManager.OpenPatientActions`).

### 2.1 Data layer (ScriptableObjects)

Everything a designer authors lives as a `ScriptableObject` + a `[Database]` container that holds a master `List<T>`. This is the consistent pattern across the whole project:

| Domain | Template asset | Database container |
|---|---|---|
| Allergens | `AllergenData` | `AllergenDatabase` |
| Differentials/diagnoses | `DifferentialData` | `DifferentialDatabase` |
| Disease stages (reusable) | `DiseaseStageTemplate` | *(referenced directly, no DB — attached per-stage)* |
| Interventions | `InterventionData` | `InterventionDatabase` |
| Drug interactions | `DrugInteractionRule` | `DrugInteractionRuleDatabase` *(new)* |
| Patient conditions (a "case") | `PatientCondition` | *(one asset per case, no DB list needed yet)* |
| Patient identity | `PatientProfile` | *(one asset per patient)* |
| Exam sites | `ExaminationTemplate` | `ExaminationDatabase` |
| History questions | `HistoryQuestionTemplate` | `HistoryQuestionDatabase` |
| Imaging requests | `ImagingRequestTemplate` | `ImagingRequestDatabase` |
| Normal imaging fallback | — | `ImagingNormalDatabase` |
| Lab tests | `LabTestTemplate` | `LabTestDatabase` |
| Lab panels | `LabPanelTemplate` | `LabPanelDatabase` |
| Items | `ItemData` | *(referenced directly from Cupboard contents)* |

**Design intent:** designers build content entirely in the Inspector without touching code. Every new disease, drug, or question is "create asset → drag into database → drag references between assets." This has held up well and should be preserved for any new content type.

### 2.2 Per-patient runtime state

A patient in the world is a `PatientController` (movement/state-machine) plus, as of this session, a `PatientVitalsController` (physiology). These are deliberately split:

- **`PatientController`** owns: NavMeshAgent movement, `PatientStateMachine` (Idle/Sitting/Moving/Sleeping), which `HospitalStation` it's at, `currentStageIndex` (the single source of truth for "which stage is this patient in").
- **`PatientVitalsController`** owns: live vitals (HR, BP, SpO2, Temp, RR), variance/jitter, timed `VitalModifier` effects from interventions, and stage-progression checking (time-based or vital-threshold-based, per `DiseaseStageTemplate.progressionType`).

Both read `PatientCondition` + `PatientStage` + `DiseaseStageTemplate` as the "hidden answer key," and both are components living on the same patient GameObject — no singleton involved, correctly scoped to the instance they describe.

### 2.3 UI navigation

`UINavigator` is a single generic stack-based screen router. Every flow (history questions, exam site drill-down, drawing samples, imaging, cupboards, interventions) is built by a static `*FlowBuilder` class that returns a `ListScreenRequest` or `AnswerableListRequest`, which a generic `SelectableListScreen` / `AnswerableListScreen` renders. This means:

- Adding a new flow never requires a new screen *type* — only a new `*FlowBuilder` and (if the shape is genuinely new) a new request struct.
- `ScreenIds` is the map from string ID → registered `GameObject` screen, wired once in the `UINavigator` Inspector.
- `UIManager` is the single place that holds references to every global database (`globalHistoryDatabase`, `globalExamDatabase`, `globalLabPanelDatabase`, `globalImagingDatabase`, and now `globalInterventionDatabase` / `globalInteractionDatabase`) and hands them to flow builders.

This pattern has scaled cleanly through 6+ flows so far and should be the template for any future data-entry-style UI.

---

## 3. The Treatment loop (built this session)

### 3.1 Problem it solves

Prior to this session, `InterventionData` had a full data model (allergens, adverse effects, vital modifiers, drug interactions, kit requirements) but nothing at runtime ever read it. There was no way to give a patient anything, no live vitals, and no stage progression driven by treatment.

### 3.2 Components added

| File | Role |
|---|---|
| `InterventionCategoryGroups.cs` | Static mapping: `InterventionCategory` → `InterventionGroup` (UI grouping only, no gameplay logic) |
| `DrugInteractionRuleDatabase.cs` | Container for `DrugInteractionRule` assets (previously orphaned, never loaded by anything) |
| `PatientVitalsController.cs` | Per-patient live vitals + stage progression (see 2.2) |
| `PatientDeathHandler.cs` | Singleton notification point for patient death (currently a thin hook — reputation/scoring not yet built) |
| `InterventionProcessor.cs` | Singleton. Handles *timing* — instant vs. `performDuration`-based interventions (mirrors `ImagingProcessor`) |
| `InterventionAdministrator.cs` | Static resolver. The single place allergy → drug interaction → stage-appropriateness → adverse effect → outcome gets resolved, for **every** intervention category, not just drugs |
| `InterventionFlowBuilder.cs` | UI: Group select → filtered list select, branching on `requiresPrimaryItem` |

### 3.3 Key design decision: not every intervention needs an item

`InterventionCategory` includes `Counseling`, `Administrative`, and `Handoff` — none of these come from the player's pocket. Rather than special-case by category (which breaks down immediately for `LifeSupport`, since CPR needs no item but defibrillation does), `InterventionData` got two new **explicit, per-asset** fields:

```csharp
public bool requiresPrimaryItem = true;   // false = always available, no inventory check
public float performDuration = 0f;         // 0 = instant, >0 = timed via InterventionProcessor
```

`InterventionAdministrator` branches on `requiresPrimaryItem`, not on category. Category only drives which *group* the intervention shows up under in the UI (`InterventionCategoryGroups`), which is a purely cosmetic/navigational concern kept fully separate from resolution logic.

### 3.4 Resolution order (`InterventionAdministrator.TryAdminister`)

1. Kit requirement check (`KitRequirementChecker`, reused from labs)
2. Primary item check — only if `requiresPrimaryItem == true`
3. Allergy check — explicit `InterventionData.allergicReactionEffect` (not inferred from list order)
4. Active drug interaction check — via `PlayerInterventionHistory.GetActiveDrugs` + `DrugInteractionRuleDatabase.FindRule`
5. Stage-appropriateness lookup — is this intervention listed in the *current* stage's `availableInterventions`? In another stage of the same disease? In neither?
6. Adverse effect resolution — allergy > interaction > current-stage `AdverseTrigger.Always` >  other-stage `IfWrongStage`/`Always` > `inappropriateUseEffect` if not indicated anywhere
7. Log administration (`PlayerInterventionHistory`) — happens *before* effects apply, so interaction windows start immediately
8. Apply `VitalModifier`s to `PatientVitalsController`
9. If the fired adverse effect `isFatal`, jump straight to the fatal end-state stage and return
10. Otherwise apply the stage's intended `InterventionOutcome` (Cure / Halt / Worsen / NoEffect)
11. Consume kit items + primary item, notify inventory UI

This function is intentionally the **only** place all of these signals combine. Anything that needs a new rule type in future gets a new step here, not a new place scattered across UI code.

### 3.5 Known deliberate omissions (not bugs — scoped out on purpose)

- **Multi-step procedures** (e.g. incision → suture as separate sub-actions) are not modeled. Current shape is "pick from list → wait `performDuration` → resolve." A real multi-step procedure needs a different interaction shape (closer to `WashingStation`'s hold-to-complete than `ImagingProcessor`'s fire-and-wait). Deferred until 2-3 real interventions actually need it.
- **Held-input life support** (continuous CPR with rhythm/quality timing) — same reasoning, deferred.
- **Instant vs. end-of-duration adverse effect detection** — currently, resolution (including allergy detection) happens *after* `performDuration` elapses, same as imaging results land after `processingDuration`. This means an allergic reaction to an IV push doesn't get flagged until the "administer" animation/wait finishes. Realistic for a slow infusion, less realistic for a bolus. Not yet split into a "validate now / apply later" two-phase call — only worth doing once it's clear which categories actually need the distinction.

---

## 4. Known architectural issue: singleton sprawl (found this session, not yet fixed)

### 4.1 The bug that surfaced it

A `NullReferenceException` in `InterventionAdministrator.TryAdminister` traced to `PlayerInterventionHistory.Instance` being null — the GameObject holding that singleton was simply never added to the scene. The failure was silent at every layer above it (nullable chaining, empty lists) until the exact code path that dereferenced `.Instance` ran for the first time.

### 4.2 The actual pattern problem

The project currently has ~13 singletons. Auditing them by name reveals an inconsistency:

**`PlayerInventory` is *not* a singleton** — it's a component living directly on the Player prefab, referenced via `GetComponent` or dragged into Inspector fields. This is correct: it's state that belongs to *one specific instance* (the player), not a true global.

**But six other `Player*`-prefixed classes *are* singletons**, purely because that was the fastest way to get a static access point from deep inside static flow-builder methods:

- `PlayerLabOrders`
- `PlayerLabResults`
- `PlayerImagingResults`
- `PlayerInterventionHistory`
- `PlayerTabletHistory`
- `PlayerTabletExam`
- `PlayerIKDrop`

These are conceptually identical to `PlayerInventory` — per-player state — and should be structured the same way: components on the Player prefab, passed by reference, not reached for via `.Instance`.

### 4.3 True globals (correctly singletons, keep as-is)

- `WarningUI` — one warning banner
- `ProcessingIndicatorUI` — one processing spinner
- `ImagingProcessor` — one imaging pipeline
- `InterventionProcessor` — one intervention timing pipeline
- `PatientExaminationView` — one reused exam camera
- `PatientDeathHandler` — one death-notification hub
- `GameplayInputLock` — one global input-lock counter

### 4.4 Planned fix (for tomorrow)

1. Move the six `Player*` state-holders off singleton pattern → components on Player prefab.
2. Update static flow-builder call sites to take a reference parameter instead of `.Instance` (several already do this for `PlayerInventory` — same pattern, applied consistently).
3. Add a **startup validator**: one `Awake()`/`Start()` on a bootstrap object that checks every remaining true-global singleton's `Instance != null` and logs one clear error per missing one, before gameplay starts. Converts "NRE three call-frames deep during play" into "one readable console error the moment Play is pressed."
4. Add `DontDestroyOnLoad` to true globals if/when a scene transition (e.g. menu → gameplay) is introduced — currently nothing survives a scene reload, so this exact class of bug will resurface the first time a second scene is loaded.

This is scoped as its own pass — not blocking, since the game currently runs in a single scene — but should happen before content volume grows further, since every new system currently defaults to "add another singleton" without a structural reason to do otherwise.

---

## 5. Other systems reference (for orientation, not exhaustive)

- **Inventory**: `PlayerInventory` (slot-based, max 3), `InventorySlot` (item + state + remaining uses), `KitRequirementChecker` (shared by labs and interventions), `WorldItem`/`PlayerIKDrop` (pickup/drop IK animation).
- **Labs**: `LabSampleCollector` → `SampleInstance` → `LabMachineStation.ProcessSample` → `PlayerLabResults`. Pattern: kit-check → collect → drop into a compatible machine → resolve against authored `LabPanelResult` or generate a normal-range random value.
- **Imaging**: `ImagingMachineInteract` → `ImagingProcessor.StartImaging` (coroutine, `processingDuration`) → authored `ImagingResult` or fallback to `ImagingNormalDatabase`.
- **Tablet**: `TabletViewer` (tabbed: History/Exam/Labs/Imaging), backed by `PlayerTabletHistory` / `PlayerTabletExam` records (Important Positives vs. Negatives, built from player-flagged findings during History/Exam flows).
- **Stations**: `HospitalStation` (Chair/Bed/Billing/ImagingBay), reserve/release pattern, `PatientController.OrderToStation` drives NavMesh movement + state transition on arrival.
- **Player state machine**: Idle/Moving/Sitting/WashingHands/ExaminingPatient — same `IPlayerState`/`PlayerStateMachine` shape as the patient's own state machine (`IPatientState`/`PatientStateMachine`), kept intentionally parallel for consistency.

---

## 6. Suggested order of work for next session

1. **Singleton refactor** (Section 4.4) — do this first since it's foundational and low-risk to defer bugs elsewhere while it's outstanding.
2. **Startup validator** — cheap, high-value, catches the *next* missing-singleton bug at Play-time instead of mid-test.
3. Resume content/feature work on the Treatment loop once the ground is stable — multi-step procedures or held-input life support, if you're ready to design that interaction shape.
4. Revisit whether `PatientDeathHandler` needs real scoring/reputation hooks yet, or stays a stub.

---

*End of document.*
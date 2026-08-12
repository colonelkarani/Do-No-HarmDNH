# Do No Harm (DNH) — Game Design & Technical Architecture

> **Last updated:** August 2026  
> **Engine:** Unity (Cinemachine, Input System, NavMesh, TextMeshPro)  
> **Primary scene:** `Assets/Scenes/RealScene.unity`  
> **Codebase:** ~103 C# scripts in `Assets/Scripts/`

---

## Table of Contents

1. [Vision & Elevator Pitch](#1-vision--elevator-pitch)
2. [Core Gameplay Loop](#2-core-gameplay-loop)
3. [High-Level Architecture](#3-high-level-architecture)
4. [Project Structure](#4-project-structure)
5. [Data Model](#5-data-model)
6. [System Specifications](#6-system-specifications)
7. [UI & Navigation Flows](#7-ui--navigation-flows)
8. [Interaction Model](#8-interaction-model)
9. [Implemented vs Planned](#9-implemented-vs-planned)
10. [Known Flaws & Technical Debt](#10-known-flaws--technical-debt)
11. [Future Plans — Making This Game Awesome](#11-future-plans--making-this-game-awesome)
12. [Content Authoring Guide](#12-content-authoring-guide)
13. [Appendix: Script Inventory](#13-appendix-script-inventory)

---

## 1. Vision & Elevator Pitch

**Do No Harm** is a first-person medical simulation where the player acts as a clinician in a 3D hospital. The goal is not just to "pick the right answer" — it is to **think like a doctor**: take a structured history, perform a focused exam, order the right investigations with the right equipment, build a differential diagnosis with evidence, and administer safe, timely treatment.

The game blends:
- **Procedural realism** — you need gloves, the right tube, and a sterile technique to draw blood
- **Clinical reasoning** — findings are logged to a tablet; positives and negatives matter
- **Time pressure (planned)** — disease stages advance; vitals drift; wrong delays hurt the patient
- **Consequence (planned)** — adverse drug reactions, burnout, reputation, and patient outcomes

**Target audience:** Medical students, nursing students, clinical reasoning enthusiasts, and sim-game players who want depth over arcade action.

**Tone:** Serious but approachable. Educational without being a textbook. Mistakes should feel costly but instructive.

---

## 2. Core Gameplay Loop

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         INTENDED FULL LOOP                              │
├─────────────────────────────────────────────────────────────────────────┤
│  Triage → History → Physical Exam → Investigations → Differential     │
│       → Treatment → Monitor Outcome → Debrief                          │
└─────────────────────────────────────────────────────────────────────────┘
```

### Current playable loop (MVP)

| Phase | Status | What the player does |
|-------|--------|----------------------|
| **Arrive & interact** | ✅ Done | Walk hospital, press interact near patient |
| **Take history** | ✅ Done | Category → (ROS system) → question → tag +/- on tablet |
| **Physical exam (chart)** | ✅ Done | System → Exam type → Site → tag +/- on tablet |
| **Physical exam (bedside)** | ✅ Done | Cinemachine camera + body-region hotspots |
| **Order labs** | ✅ Done | Select sample source → panel → kit check → collect sample |
| **Process labs** | ✅ Done | Drop sample at lab machine → results on tablet |
| **Order imaging** | ✅ Done | Patient at imaging bay → modality console → region → study |
| **Review tablet** | ✅ Done | History / Exam / Labs / Imaging tabs |
| **Route patient** | ✅ Done | Send to Chair / Bed / Billing / Imaging Bay |
| **Inventory management** | ✅ Done | 3 slots, pick up / drop / dispose / select |
| **Hand hygiene** | ✅ Done | Timed wash at sink with progress bar |
| **Build differential** | ⚠️ Partial | Logic exists (`PlayerDiagnosisLogic`); **no UI** |
| **Administer treatment** | ❌ Not built | Data model complete; **no runtime** |
| **Disease progression** | ❌ Not built | Stages defined; `currentStageIndex` never advances |
| **Scoring / debrief** | ❌ Not built | Reputation, burnout referenced in data only |

---

## 3. High-Level Architecture

### 3.1 Three State Machines

The game orchestrates behavior through **three parallel finite state machines**, all using the same interface pattern (`EnterState`, `UpdateState`, `ExitState`):

| FSM | Owner | States |
|-----|-------|--------|
| **Player** | `PlayerController` | Idle, Moving, Sitting, WashingHands, ExaminingPatient |
| **Patient** | `PatientController` | Idle, Moving, Sitting, Sleeping |
| **UI** | `UIManager` → `UIStateMachine` | HUD + 12 menu states |

The UI state machine adds **stack-based back navigation**: `ChangeState` pushes the previous state; `GoBack` pops; `GoToRoot` clears the stack.

### 3.2 ScriptableObject Data Layer

Content is **data-driven**. Global templates live in databases; per-case overrides live on `PatientCondition` stages.

```
Global Database (ScriptableObject)
    └── Template assets (HistoryQuestionTemplate, ExaminationTemplate, LabPanelTemplate, …)
            └── Per-case overrides in PatientCondition.stages[]
                    ├── historyClues[]      → positive answers for THIS patient
                    ├── examinationClues[]  → positive findings for THIS patient
                    ├── panelResults[]      → abnormal lab values for THIS stage
                    ├── imagingResults[]    → abnormal imaging for THIS stage
                    └── availableInterventions[] → what can be given at this stage
```

**Design principle:** The player always queries the **global template list** (all possible questions, all exam sites). Whether a finding is positive is determined by whether a matching clue exists in the patient's **current disease stage**.

### 3.3 Singleton Services

Runtime patient data is stored in scene-scoped singletons:

| Singleton | Responsibility |
|-----------|----------------|
| `PlayerTabletHistory` | Per-patient history chart (positives / negatives) |
| `PlayerTabletExam` | Per-patient exam chart |
| `PlayerLabOrders` | Which panels were ordered per patient |
| `PlayerLabResults` | Processed lab results per patient |
| `PlayerImagingResults` | Imaging results per patient |
| `ImagingProcessor` | Async imaging coroutine + normal fallback |
| `PatientExaminationView` | Bedside exam camera + hotspot system |
| `PlayerIKDrop` | Hand IK animation for placing items |
| `WarningUI` | Toast warnings (missing kit, results ready) |
| `ProcessingIndicatorUI` | "Processing…" overlay during imaging |

No `DontDestroyOnLoad` — all are scene-bound.

### 3.4 Architecture Diagram

```
                    ┌──────────────────┐
                    │   UIManager      │  ← God object: DBs, panels, context, states
                    │  (UIStateMachine)│
                    └────────┬─────────┘
                             │ contextPatient, contextPlayer
         ┌───────────────────┼───────────────────┐
         ▼                   ▼                   ▼
┌─────────────────┐  ┌───────────────┐  ┌──────────────────┐
│ PlayerController│  │PatientController│ │ TabletViewer     │
│ (Player FSM)    │  │ (Patient FSM)  │ │ (reads all       │
└────────┬────────┘  └───────┬───────┘ │  Player*Results)  │
         │                   │         └──────────────────┘
         │ Interact()        │ condition + profile
         ▼                   ▼
┌─────────────────────────────────────────┐
│           IInteractable                 │
│  PatientInteract | WorldItem | LabMachine│
│  ImagingMachine | DropZone | WashStation│
└─────────────────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────────┐
│     ScriptableObject Content            │
│  PatientCondition | GlobalHistoryDB | … │
└─────────────────────────────────────────┘
```

---

## 4. Project Structure

```
Do No Harm(DNH)/
├── design.md                          ← You are here
├── Assets/
│   ├── Scripts/                       ← 103 C# game scripts
│   │   ├── Camera/                    CameraFramingHelper
│   │   ├── Data/
│   │   │   ├── MedicalEnums.cs        All domain enums (20+)
│   │   │   ├── CaseLogic/             Cases, diagnoses, interventions
│   │   │   ├── History/               History & exam templates + DBs
│   │   │   ├── Imaging/               Imaging request templates + DBs
│   │   │   ├── Items/                 ItemData
│   │   │   └── Labs/                  Lab panels, tests, kit checker
│   │   ├── Editor/                    CaseCreatorWindow (commented out)
│   │   ├── Interactables/             World interaction components
│   │   ├── Patient/
│   │   │   ├── Examination/           Bedside exam camera/hotspots
│   │   │   ├── States/                Patient FSM
│   │   │   └── PatientController.cs
│   │   ├── Player/
│   │   │   ├── States/                Player FSM
│   │   │   └── PlayerController.cs, IK, drop, consumables
│   │   ├── Systems/                   Runtime patient-data services
│   │   ├── UI/
│   │   │   ├── Core/                  UIManager, UIStateMachine, IUIState
│   │   │   ├── Panels/                20+ UI panel MonoBehaviours
│   │   │   └── States/                13 UI state classes
│   │   └── World/                     HospitalStation
│   ├── DataBase/                      ScriptableObject content
│   │   ├── CaseDatabase/              e.g. MI.asset (myocardial infarction)
│   │   ├── GlobalDataBases/           GlobalHistoryDB, GlobalExamDB, …
│   │   ├── HistoryQuestions/          Per-question .asset files
│   │   ├── ExaminationDB/
│   │   ├── Imaging/
│   │   ├── Labs/
│   │   ├── ItemData/                  Gloves, Syringe, EDTA Tube, …
│   │   └── PatientProfiles/
│   ├── Scenes/
│   │   ├── RealScene.unity            Primary playable scene
│   │   └── SampleScene.unity
│   └── UI/                            Prefabs, fonts, sprites
└── EditorThemes/                      Unity editor theming (non-game)
```

---

## 5. Data Model

### 5.1 Case Answer Key — `PatientCondition`

The central case asset. Contains the hidden truth and the visible differential pool.

| Field | Purpose |
|-------|---------|
| `trueDiagnoses` | Hidden answer key — what the patient actually has |
| `caseSpecificDifferentials` | Visible suspect list shown to player (true dx must be in here) |
| `urgency` | Triage level: Routine / Urgent / Critical |
| `stages[]` | Disease progression stages (see below) |

### 5.2 Disease Stage — `DiseaseStage`

Each stage is a snapshot of the patient's clinical state.

| Category | Fields | Used at runtime? |
|----------|--------|------------------|
| **Identity** | `stageName`, `isHealedEndState`, `isFatalEndState` | ❌ Not yet |
| **Timing** | `durationInSeconds`, `progressionType`, vital thresholds | ❌ Not yet |
| **Vitals** | HR, BP, SpO2, temp, RR + variance | ❌ Not yet |
| **History** | `historyClues[]` | ✅ Yes |
| **Exam** | `examinationClues[]` | ✅ Yes |
| **Labs** | `labResults[]`, `panelResults[]` | ✅ Yes |
| **Imaging** | `imagingResults[]` | ✅ Yes |
| **Treatment** | `availableInterventions[]` | ❌ Not yet |

**Stage capture:** When a lab sample is collected or imaging is ordered, `patient.currentStageIndex` is frozen on the `SampleInstance` / captured in the imaging coroutine. Results reflect the stage at order time, not processing time.

### 5.3 Patient Identity — `PatientProfile`

Demographics and background that filter content (e.g., skip O&G questions for male patients).

- Name, age, sex, PMH, allergies, home medications

### 5.4 Differential Reasoning — `DifferentialData`

Each diagnosis in the master list carries clinical reasoning metadata:

| Field | Purpose |
|-------|---------|
| `pathognomonicExamSigns` | Findings that strongly support this dx |
| `supportingHistoryQuestions` | History answers that support this dx |
| `redFlagExamRulesOut` | Findings that rule this dx out |
| `redFlagHistoryRulesOut` | History answers that rule this dx out |
| `standardInvestigations` | Typical workup panels for this dx |

**Planned use:** Auto-suggest differentials, score player reasoning, hint system.

### 5.5 Interventions — `InterventionData`

Fully modeled pharmacological and procedural interventions:

- Route, dosage, primary item, procedural kit requirements
- Allergen cross-check list
- `VitalModifier` (HR/BP/SpO2/RR changes with timing)
- `AdverseEffect` (reputation penalty, burnout, fatality flag)
- Linked via `StageIntervention` → `InterventionOutcome` (Cures / Halts / Worsens / NoEffect)

### 5.6 Global Templates

| Template | Database | Key fields |
|----------|----------|------------|
| `HistoryQuestionTemplate` | `HistoryQuestionDatabase` | Category, ROS systems, parent/follow-up rules, default negative answer |
| `ExaminationTemplate` | `ExaminationDatabase` | Body part, exam type, required tool, default negative finding |
| `LabPanelTemplate` | `LabPanelDatabase` | Sample source, kit requirements, component test list |
| `LabTestTemplate` | `LabTestDatabase` | Units, sex-specific normal ranges (`NamedRange`) |
| `ImagingRequestTemplate` | `ImagingRequestDatabase` | Modality, body region, processing duration |
| `ItemData` | (direct assets) | Category, usage type, disposal method, sterility flag |

### 5.7 Domain Enums — `MedicalEnums.cs`

Central enum file covering the full medical domain:

- `MedicalSystem`, `ExamType`, `ExamAction`, `BodyRegion`, `SampleSourceType`
- `ImagingModality`, `InterventionCategory`, `RouteOfAdministration`
- `KitRequirementType` (Required / Safety / BestPractice)
- `ItemState` (Unused / InUse / Used / Contaminated)
- `StageProgressionType`, `TriageUrgency`, `InterventionOutcome`, `AdverseTrigger`
- And more — see file for full list

---

## 6. System Specifications

### 6.1 Player System

**Files:** `Player/PlayerController.cs`, `Player/States/*`, `Player/PlayerIKDrop.cs`, `Player/PlayerDropAtFeet.cs`, `Player/PlayerUseConsumable.cs`

| Feature | Implementation |
|---------|-----------------|
| Movement | Rigidbody, camera-relative, sprint multiplier |
| Jump | Ground check + jump buffer |
| Interaction | OverlapSphere → closest `IInteractable` → prompt text |
| Input | Unity Input System (`InputActionReference`) |
| States | Idle ↔ Moving; Sit toggle; Wash; Examine |

**State transitions:**
```
Idle ←→ Moving
Idle → Sitting (toggle)
Idle/Moving → ExaminingPatient (via patient menu OR examine key — see bugs)
Any → WashingHands (via WashingStation)
```

### 6.2 Patient System

**Files:** `Patient/PatientController.cs`, `Patient/PatientInteractable.cs` (class: `PatientInteract`), `Patient/States/*`

| Feature | Implementation |
|---------|-----------------|
| Movement | NavMeshAgent to `HospitalStation.TargetPosition` |
| Station reservation | `TryReserve` / `Release` — one patient per station |
| Animation | Walk, sit, sleep via Animator |
| Case data | `PatientCondition condition`, `PatientProfile profile`, `int currentStageIndex` |
| Current stage | `CurrentStage` property → `condition.stages[currentStageIndex]` |

**Note:** Patient initializes in `PatientMovingState`, not Idle. Movement in `ApplyPatientMovement()` is commented out; actual movement happens via `OrderToStation()`.

### 6.3 History Taking

**Flow:**
```
PatientAction → History → Category (e.g. Presenting Complaint, ROS)
    → [if ROS] System (e.g. Cardiovascular)
    → Question list
    → Show patient answer
    → Player tags: Positive / Negative → logged to tablet
```

**Positive answer resolution:**
1. Look up `HistoryClue` in `patient.CurrentStage.historyClues` matching the question template
2. If found → use `patientAnswerText` / `chartNote`
3. If not found → use template's `defaultNegativeAnswer`

**Follow-ups:** Questions can have parent questions; follow-ups only appear after parent is asked.

**Sex filtering:** O&G category skipped for male patients in `HistoryCategorySelectUI`.

**Storage:** `PlayerTabletHistory` — per-patient dictionary, entries split into Important Positives / Negatives.

### 6.4 Physical Examination

**Two modes:**

#### A. Chart Exam (UI menu)
```
PatientAction → Exam → System → Exam Type (Inspection/Auscultation/Percussion/Palpation)
    → Site list (filtered from ExaminationDatabase)
    → Show finding → Player tags Positive/Negative → tablet
```

Same positive/negative resolution pattern as history, using `ExaminationClue` on the current stage.

#### B. Bedside Exam (3D)
- `PatientExaminationView` activates Cinemachine exam camera, freezes patient animator
- `PatientExamViewpoints` — per-`BodyRegion` camera + hotspot marker transforms
- `ExamHotspot` + `ExamHotspotClickHandler` — raycast clicks move camera between body regions
- Entered via PatientAction "Examine (bedside)" or examine key

**Gap:** `ExaminationTemplate.requiredTool` and `ExamAction` enum are **not enforced** at runtime.

### 6.5 Labs & Investigations

**Collection flow:**
```
PatientAction → Draw Sample → Sample Source (Blood/Urine/…)
    → Panel list (filtered by source)
    → KitRequirementChecker.Check(panel.requiredKitItems, inventory)
        → RequiredToProceed: blocks if missing
        → SafetyRequired / BestPractice: flags set but not consumed (see flaws)
    → SampleInstance added to tube GameObject
    → stageIndexAtCollection = patient.currentStageIndex
    → PlayerLabOrders.MarkOrdered()
```

**Processing flow:**
```
Interact with LabMachineStation
    → Find compatible SampleInstance in inventory
    → IK drop animation (sample destroyed)
    → ProcessSample():
        → Lookup authored LabPanelResult in sample's captured stage
        → Fill missing components with random normal values (sex-aware via NamedRange)
        → PlayerLabResults.AddResult()
```

**Kit requirement types:**

| Type | Intended behavior | Current behavior |
|------|-------------------|------------------|
| `RequiredToProceed` | Block collection | ✅ Works |
| `SafetyRequired` | Allow but penalize (no gloves) | ⚠️ Flag set, no penalty |
| `BestPractice` | Allow but lower score | ⚠️ Flag set, no penalty |

### 6.6 Imaging

**Flow:**
```
Patient at ImagingBay
    → Interact with ImagingMachineInteract
    → Region select → Request select (filtered by modality + region)
    → ImagingProcessor.StartImaging() [coroutine]
        → ProcessingIndicatorUI for request.processingDuration seconds
        → Lookup authored ImagingResult in current stage
        → OR BuildNormalResult() from ImagingNormalDatabase
        → PlayerImagingResults.AddResult()
        → WarningUI notification
```

**Remote console:** UI stays open when player walks away from patient (only imaging states exempt from auto-close).

### 6.7 Clinical Tablet

**File:** `UI/Panels/TabletViewer.cs`

Toggle via input action. Four tabs reading from singleton services:

| Tab | Data source | Display |
|-----|-------------|---------|
| History | `PlayerTabletHistory` | Positives / Negatives grouped |
| Exam | `PlayerTabletExam` | Positives / Negatives grouped |
| Labs | `PlayerLabResults` | Panel results with component values |
| Imaging | `PlayerImagingResults` | Study list → image + radiology report |

### 6.8 Inventory & Items

**Files:** `Systems/PlayerInventory.cs`, `UI/Panels/InventoryUI.cs`, `Interactables/WorldItem.cs`, `Interactables/DropZone.cs`

| Feature | Detail |
|---------|--------|
| Capacity | 3 slots |
| Selection | Cycle selected slot; visual highlight |
| Pickup | `WorldItem.Interact()` → IK animation → add to inventory |
| Drop | Q key → `DropAtFeet` spawns world item |
| Dispose | Drop in bin filtered by `DisposalMethod` |
| Item states | Unused → InUse → Used / Contaminated |
| Sample tubes | Get `SampleInstance` component when filled; `filledIcon` in UI |

**Gap:** Sterility (`requiresSterility`) and contamination (`SampleState.Contaminated`) are modeled but not enforced.

### 6.9 Hospital Stations

**File:** `World/HospitalStation.cs`

| Station | Patient state on arrival |
|---------|-------------------------|
| Chair | Sitting |
| Bed | Sleeping |
| Billing | Idle |
| ImagingBay | Idle (required for imaging orders) |

One patient per station via `TryReserve` / `Release`.

### 6.10 Diagnosis System (Incomplete)

**File:** `Systems/PlayerDiagnosisLogic.cs`

Logic exists:
- `AddDifferential(data)` — add to working list
- `RemoveDifferential(data)` — remove from working list
- `AddReasonTo(data, findingText, isPositive)` — log supporting/ruling evidence

**Missing:** No UI panel calls any of these methods. No scoring. No case completion check.

### 6.11 Interventions & Treatment (Data Only)

**Files:** `Data/CaseLogic/InterventionData.cs`, `InterventionDatabase.cs`, `DrugInteractionRule.cs`

Fully modeled:
- Drug routes, dosages, kit requirements, vital modifiers, adverse effects
- Stage-linked outcomes (cure, halt, worsen, no effect)
- Drug-drug interaction rules

**Missing:** Zero runtime code applies interventions, checks kits, modifies vitals, triggers adverse effects, or advances stages.

### 6.12 Hand Hygiene

**File:** `Interactables/WashingStation.cs` + `Player/States/WashingHandsState.cs`

Timed interaction with progress bar. Transitions player to washing state, blocks movement, returns to idle on completion.

---

## 7. UI & Navigation Flows

### 7.1 Patient Action Menu Tree

```
HUD
└── PatientActionUI
    ├── Take History
    │   └── HistoryCategorySelect
    │       ├── [Direct questions for category]
    │       └── [ROS] → HistorySystemSelect → HistoryQuestionSelect
    ├── Physical Exam (chart)
    │   └── ExamSystemSelect → ExamTypeSelect → ExamSiteSelect
    ├── Examine (bedside) → PlayerExaminingState (bypasses UI)
    ├── Draw Sample
    │   └── DrawSampleSourceSelect → DrawSamplePanelSelect
    └── Send to Station
        └── StationSelect
```

### 7.2 Imaging Console Tree

```
ImagingMachineInteract (patient must be at ImagingBay)
└── ImagingRegionSelect → ImagingRequestSelect
    → async processing → results on tablet
```

### 7.2 UI Auto-Close Behavior

When the player walks beyond `interactRadius` from `contextPatient`, all UI closes **except** when operating the remote imaging console (region/request select states).

### 7.3 UI State Stack

`UIStateMachine.ChangeState(newState)` pushes current state onto a stack. `GoBack()` pops. This enables nested navigation (e.g., History → ROS → Cardiovascular → Question → Back → Back → Back → PatientAction).

**Potential issue:** Re-entering the same flow may push duplicate entries onto the stack.

---

## 8. Interaction Model

### 8.1 `IInteractable` Contract

```csharp
public interface IInteractable
{
    string GetInteractPrompt();
    void Interact(PlayerController player);
}
```

### 8.2 Implementations

| Class | File | Behavior |
|-------|------|----------|
| `PatientInteract` | `Patient/PatientInteractable.cs` | Opens patient action menu |
| `WorldItem` | `Interactables/WorldItem.cs` | Pick up item (IK animation) |
| `LabMachineStation` | `Interactables/LabMachineStation.cs` | Process sample from inventory |
| `ImagingMachineInteract` | `Interactables/ImagingMachineInteractable.cs` | Open imaging console |
| `DropZone` | `Interactables/DropZone.cs` | Dispose item by type |
| `WashingStation` | `Interactables/WashingStation.cs` | Start hand wash |

### 8.3 Detection

`PlayerController.UpdateInteractUI()` runs every frame:
1. `Physics.OverlapSphereNonAlloc` on interactable layer
2. Find closest valid `IInteractable`
3. Show/hide prompt text
4. On interact press → `cachedInteractable.Interact(this)`

---

## 9. Implemented vs Planned

| System | Data Model | Runtime Logic | UI | Content |
|--------|-----------|---------------|-----|---------|
| Player movement | — | ✅ | — | — |
| Patient NavMesh | — | ✅ | — | — |
| History taking | ✅ | ✅ | ✅ | Partial (CVS questions exist) |
| Chart exam | ✅ | ✅ | ✅ | Partial |
| Bedside exam | ✅ | ✅ | — | Partial (hotspots) |
| Lab collection | ✅ | ✅ | ✅ | CBC panel exists |
| Lab processing | ✅ | ✅ | — | — |
| Imaging | ✅ | ✅ | ✅ | Partial |
| Clinical tablet | — | ✅ | ✅ | — |
| Inventory | ✅ | ✅ | ✅ | Gloves, syringe, tubes |
| Hand washing | — | ✅ | ✅ | — |
| Station routing | ✅ | ✅ | ✅ | — |
| Differential dx | ✅ | ⚠️ Logic only | ❌ | MI case exists |
| Interventions | ✅ | ❌ | ❌ | — |
| Disease progression | ✅ | ❌ | ❌ | — |
| Vital monitor | ✅ | ❌ | ❌ | — |
| Drug interactions | ✅ | ❌ | — | — |
| Scoring / burnout | ✅ (fields) | ❌ | ❌ | — |
| Case win/loss | — | ❌ | ❌ | — |
| Editor case tool | — | ❌ (commented) | — | — |

---

## 10. Known Flaws & Technical Debt

### 10.1 Critical / Functional Bugs

| # | Issue | Location | Impact |
|---|-------|----------|--------|
| 1 | **Examine key without patient target** | `IdleState.cs:13`, `MovingState.cs` | Pressing examine with no `currentPatientTarget` set → null reference in `ExaminingPatientState.EnterState` |
| 2 | **Disease progression never runs** | `PatientController.currentStageIndex` | Read everywhere, never incremented. Stages, vitals, thresholds, duration — all dead data |
| 3 | **Intervention system unimplemented** | All of `InterventionData` / `StageIntervention` | Treatment gameplay doesn't exist despite full data model |
| 4 | **Diagnosis UI missing** | `PlayerDiagnosisLogic.cs` | Never called from any panel; differential building impossible for player |
| 5 | **Drug interactions unused** | `DrugInteractionRule.cs`, `PatientProfile.currentHomeMedications` | Home meds stored but never checked against ordered drugs |

### 10.2 Architectural Concerns

| # | Issue | Impact |
|---|-------|--------|
| 6 | **Singleton proliferation** (10+) | Hard to test, hard to support multi-scene, no DI/service locator |
| 7 | **UIManager is a god object (✅Fixed)**| Holds 4 databases, 12+ panel refs, 12+ state refs, 10+ context fields. High coupling |
| 8 | **Duplicate per-patient dictionary pattern** | `PlayerLabOrders`, `PlayerLabResults`, `PlayerImagingResults`, `PlayerTabletHistory`, `PlayerTabletExam` all repeat the same `Dictionary<PatientController, …>` pattern with no shared base |
| 9 | **Duplicate UI logic (✅Fixed)** | `HistoryQuestionSelectUI` and `ExamSiteSelectUI` share nearly identical "ask → answer → +/- buttons" flow with no shared base class or component |
| 10 | **UIStateMachine stack bug potential(✅Fixed by removing state machine)** | `ChangeState` always pushes, including re-entering same flow; deep navigation may produce unexpected back behavior |
| 11 | **Orphaned `InvestigationsSelectUI`(✅Fixed by removing state machine)** | Not registered in `UIManager`; superseded by `DrawSamplePanelSelectUI` |
| 12 | **`ExaminationIconsToggle` is a stub** | Only logs to console; `UIManager.ExaminationBoxes` list unused |

### 10.3 Code Quality Issues

| # | Issue | Location |
|---|-------|----------|
| 13 | **Runtime ScriptableObject creation** | `WorldItem.cs` — `ScriptableObject.CreateInstance<ItemData>()` for fallback items leaks assets |
| 14 | **Kit safety flags ignored** | `KitRequirementChecker` sets `hasSafetyIssue` but nothing consumes it for penalties |
| 15 | **History negative chart note bug** | When saving as negative, may pass positive `chartNote` text instead of `defaultNegativeChartNote` |
| 16 | **Lab machine timing race** | `ProcessSample()` runs immediately while IK drop coroutine still playing; sample destroyed mid-animation |
| 17 | **Patient starts in MovingState** | `PatientController.Awake()` → `patientMovingState` — likely unintended |
| 18 | **Large commented-out dead code** | `PatientController.ApplyPatientMovement()`, `IdleState.ApplyMovement()`, entire `CaseCreatorWindow.cs` |
| 19 | **Inconsistent null-safe singleton access** | Mix of `?.` and direct `.Instance` — `WarningUI.Instance.ShowWarning` throws if missing |
| 20 | **Debug logs in production paths** | `HospitalStation.CheckPatientArrived`, diagnosis logic, etc. |

### 10.4 Naming Inconsistencies (file vs class)

| File | Actual Class Name |
|------|-------------------|
| `PatientInteractable.cs` | `PatientInteract` |
| `ImagingMachineInteractable.cs` | `ImagingMachineInteract` |
| `PlayerUseConsumable.cs` | `UseConsumable` |
| `PlayerDropAtFeet.cs` | `DropAtFeet` |
| `WarningTextUI.cs` | `WarningUI` |
| `ProcessIndicatorUI.cs` | `ProcessingIndicatorUI` |
| `PatientExamViewports.cs` | `PatientExamViewpoints` |

### 10.5 Missing Feature Enforcement

These are modeled in data/enums but have **zero runtime enforcement**:

- `ExaminationTemplate.requiredTool` — bedside exam doesn't check inventory
- `ExamAction` enum — no exam actions triggered at runtime
- `requiresSterility` / `SampleState.Contaminated` — contamination never applied
- `DiseaseStage` vital variance fields — no vital monitor exists
- `AdverseTrigger` conditions — no intervention executor
- `TriageUrgency` — no triage gameplay

---

## 11. Future Plans — Making This Game Awesome

### Phase 1: Complete the Clinical Loop (High Priority)

These turn the current "investigation sandbox" into an actual game with win/loss.

#### 1.1 Differential Diagnosis UI
- Panel accessible from patient action menu and tablet
- Browse `caseSpecificDifferentials` pool
- Add/remove diagnoses; drag findings from tablet as +/- reasons
- Visual rank indicator (most likely → least likely)
- Wire to existing `PlayerDiagnosisLogic`

#### 1.2 Case Evaluation & Scoring
- "Submit Diagnosis" button when player is confident
- Score against `trueDiagnoses`:
  - Correct primary dx → win
  - Close differential (same system) → partial credit
  - Dangerous miss (red flags ignored) → fail + debrief
- Track: time to diagnosis, unnecessary tests ordered, hygiene violations, missed red flags

#### 1.3 Disease Progression Engine
- `DiseaseProgressionManager` singleton:
  - Tick `durationInSeconds` per stage
  - Monitor vital thresholds (`StageProgressionType`)
  - Advance `currentStageIndex` → new clues/results become active
  - Fatal end states trigger game over
  - Healed end states trigger win (if correct treatment given)
- This creates **urgency** — the game's core tension

#### 1.4 Vital Sign Monitor
- Bedside monitor UI showing live vitals from current stage
- Physiological variance simulation (HR ± variance, BP drift)
- Visual/audio alarms when vitals cross thresholds
- Vitals react to interventions (via `VitalModifier`)

### Phase 2: Treatment & Consequences (Medium Priority)

#### 2.1 Intervention System
- `InterventionExecutor` service:
  - Validate kit requirements (reuse `KitRequirementChecker`)
  - Check allergies against `InterventionData.containsAllergens`
  - Check drug interactions via `DrugInteractionRule`
  - Apply `VitalModifier` over time (coroutine-based drift)
  - Roll `AdverseEffect` based on `AdverseTrigger`
  - Resolve `InterventionOutcome` → advance/sustain/regress stage
- UI: intervention menu from patient action panel, filtered by `availableInterventions` on current stage

#### 2.2 Consequence Systems
- **Reputation meter** — starts at 100; drops on errors, rises on good care
- **Burnout meter** — rises with overtime, patient deaths, adverse events; affects movement speed / UI clarity at high levels
- **Patient trust** — affects history answer quality (vague if trust is low)

#### 2.3 Contamination & Sterility
- Enforce `requiresSterility` on exam and sample collection
- Missing gloves → `ItemState.Contaminated` on tools
- Contaminated sample → false lab results or processing rejection
- Forces hand washing between patients

### Phase 3: Depth & Replayability (Medium Priority)

#### 3.1 Multiple Cases & Progression
- Case select screen with difficulty tiers (Routine → Urgent → Critical)
- Unlock new cases by completing previous ones
- "Career mode" with recurring patients, hospital reputation
- Random case generator pulling from template pools

#### 3.2 Bedside Exam Depth
- Enforce `requiredTool` — must have stethoscope selected to auscultate
- Implement `ExamAction` prompts ("Ask patient to breathe deeply", "Percuss here")
- Audio playback for auscultation findings (`ExaminationClue.auscultationAudio`)
- Visual evidence display (`ExaminationClue.visualEvidence`)

#### 3.3 Follow-Up & Dynamic History
- Follow-up questions unlock based on previous answers (partially implemented in templates)
- Patient demeanor changes with trust and pain level
- Conditional questions based on stage (new symptoms appear as disease progresses)

#### 3.4 Debrief Screen
- After case completion, show:
  - Correct diagnosis and reasoning
  - What the player got right / wrong
  - Unnecessary tests and their cost/time
  - Missed red flags with clinical significance
  - Comparison to standard workup from `DifferentialData.standardInvestigations`

### Phase 4: Polish & Production (Lower Priority)

#### 4.1 Architecture Refactor
- Extract `PatientRecordService` base class for the 5 duplicate dictionary singletons
- Introduce a lightweight service locator or DI container
- Split `UIManager` into `UIManager` (navigation) + `UIContext` (shared state) + `UIDatabaseRefs`
- Shared `FindingReviewPanel` base for history/exam +/- flow

#### 4.2 Editor Tooling
- Restore and extend `CaseCreatorWindow`:
  - Visual stage editor with clue/result linking
  - Validation: "Stage 2 references question X but no HistoryClue defined"
  - Play-test button: jump to stage N with pre-filled tablet
- Question/exam site bulk import from CSV/JSON

#### 4.3 Audio & Juice
- Heart sounds, lung sounds, bowel sounds for auscultation
- Monitor beeping, IV pump sounds, phone ringing (new patient arrival)
- Haptic feedback on critical findings
- Screen shake / vignette when patient crashes

#### 4.4 Multiplayer / Co-op (Ambitious)
- Senior/junior doctor roles: one takes history, other examines
- Shared tablet with real-time updates
- Consult system: call specialist for opinion (costs time)

### Phase 5: Educational Integration (Ambitious)

- **Board exam mode** — timed, scored, no hints; mirrors USMLE-style vignettes
- **Guided tutorial case** — voice-over mentor walks through first case
- **Reference library** — in-game medical reference unlocked by completing cases
- **Analytics dashboard** — track weak areas (cardiology vs GI vs neuro) for student self-assessment

---

## 12. Content Authoring Guide

### 12.1 Creating a New Case

1. **Create `PatientProfile` asset** — name, age, sex, PMH, allergies, home meds
2. **Create `PatientCondition` asset** — name, urgency, true diagnoses, differential pool
3. **Define stages** (at least 2: early + progressed):
   - Set baseline vitals and duration
   - Add `HistoryClue` entries linking to global question templates
   - Add `ExaminationClue` entries linking to global exam templates
   - Add `LabPanelResult` / `LabResult` for abnormal values
   - Add `ImagingResult` for abnormal studies
   - Add `StageIntervention` for available treatments
4. **Place patient prefab** in scene with `PatientController` referencing both assets

### 12.2 Adding a History Question

1. Create `HistoryQuestionTemplate` asset in `DataBase/HistoryQuestions/`
2. Set category, ROS systems, question text, default negative answer
3. Add to `GlobalHistoryDB` asset
4. For case-specific positives: add `HistoryClue` on the relevant `DiseaseStage`

### 12.3 Adding an Exam Site

1. Create `ExaminationTemplate` asset in `DataBase/ExaminationDB/`
2. Set body part, exam type, required tool, default negative finding
3. Add to `GlobalExamDB` asset
4. For case-specific positives: add `ExaminationClue` on the relevant `DiseaseStage`

### 12.4 Adding a Lab Panel

1. Create component `LabTestTemplate` assets with normal ranges
2. Create `LabPanelTemplate` — set sample source, kit requirements, component list
3. Add to `GlobalLabPanelDB`
4. For abnormal results: add `LabPanelResult` on the relevant `DiseaseStage`

### 12.5 Validation Checklist

Before shipping a case, verify:

- [ ] Every `trueDiagnosis` appears in `caseSpecificDifferentials`
- [ ] Each stage has at least one history clue and one exam clue
- [ ] Lab panels referenced in `standardInvestigations` have corresponding `panelResults` if abnormal
- [ ] At least one `StageIntervention` leads to a healed end state
- [ ] Fatal progression exists if player does nothing (time pressure)
- [ ] Red flag clues are marked `isCriticalRedFlag = true`
- [ ] Follow-up questions have valid parent references

---

## 13. Appendix: Script Inventory

### By folder (103 scripts)

| Folder | Count | Key classes |
|--------|-------|-------------|
| `Camera/` | 1 | `CameraFramingHelper` |
| `Data/` | 22 | Enums, case logic, history, exam, imaging, labs, items |
| `Editor/` | 1 | `CaseCreatorWindow` (commented out) |
| `Interactables/` | 7 | `IInteractable`, `WorldItem`, `LabMachineStation`, `SampleInstance`, … |
| `Patient/` | 12 | `PatientController`, `PatientInteract`, exam views, patient FSM |
| `Player/` | 11 | `PlayerController`, IK/drop/consumables, player FSM |
| `Systems/` | 8 | Inventory, tablet services, lab/imaging results, diagnosis logic |
| `UI/Core/` | 5 | `UIManager`, `UIStateMachine`, `IUIState`, `InteractUI`, `UIBackButton` |
| `UI/Panels/` | 20 | All panel MonoBehaviours + tablet + inventory + warnings |
| `UI/States/` | 13 | One state class per panel flow + `HUDState` |
| `World/` | 1 | `HospitalStation` |

### Global databases (ScriptableObject assets)

Located in `Assets/DataBase/GlobalDataBases/`:
- `GlobalHistoryDB.asset`
- `GlobalExamDB.asset`
- `GlobalLabPanelDB.asset`
- `GlobalInterventionDB.asset`
- `GlobalImagingDB.asset`

### Sample content

- **Case:** `DataBase/CaseDatabase/MI.asset` (myocardial infarction)
- **Items:** Gloves, Syringe, Swab, EDTA Tube, Blood Pressure Cuff
- **Lab panel:** CBC Panel with full component templates
- **History questions:** CVS questions (Chest Pain, SOB, Palpitations, Leg Swelling)

---

*This document should be updated whenever a major system is added, refactored, or when the intended vs actual behavior of a feature changes.*

# UI State Machine — Architecture & Scaling Guide

## 1. Philosophy

The UI system follows the **exact same pattern** as `PlayerStateMachine` and `PatientStateMachine`:

| Concept | Player/Patient machines | UI machine |
|---|---|---|
| Controller | `PlayerController` / `PatientController` | `UIManager` |
| States | `IdleState`, `MovingState`, `SittingState`... | `HUDState`, `PatientActionUIState`, `StationSelectUIState`... |
| State interface | `IPlayerState` / `IPatientState` | `IUIState` |
| Machine | `PlayerStateMachine` / `PatientStateMachine` | `UIStateMachine` |
| How states get data | Read fields off the controller (`controller.station`) | Read context fields off `UIManager` (`manager.contextPatient`) |
| State lifetime | Created once in `Awake()`, reused forever | Created once in `Awake()`, reused forever |

**The core rule: states never carry their own data via constructor.** They are stateless, cached singletons. Anything a state needs to know when it enters is read from shared "context" fields on the controller (`UIManager`), the same way `PatientMovingState` reads `controller.station` instead of being constructed with a station.

This is what makes the system scalable — adding a new screen never means inventing a new way of passing data around. It's always the same three moves (see Section 4).

---

## 2. Core Components

### `IUIState` (interface)
```csharp
public interface IUIState
{
    void EnterState(UIStateMachine stateMachine);
    void ExitState(UIStateMachine stateMachine);
    void UpdateState(UIStateMachine stateMachine);
}
```
No `FixedUpdateState` — UI doesn't need physics ticks, unlike the player/patient machines.

### `UIStateMachine`
Owns the current state, a **history stack** for Back navigation, and the panel-hiding logic that used to be duplicated in every state.

```csharp
public class UIStateMachine
{
    public IUIState CurrentState { get; private set; }
    public UIManager UIManager { get; private set; }
    private Stack<IUIState> history = new Stack<IUIState>();

    public UIStateMachine(UIManager uiManager, IUIState startingState)
    {
        UIManager = uiManager;
        CurrentState = startingState;
        CurrentState.EnterState(this);
    }

    public void ChangeState(IUIState newUIState)
    {
        CurrentState?.ExitState(this);
        history.Push(CurrentState);
        UIManager.HideAllPanels();
        CurrentState = newUIState;
        CurrentState.EnterState(this);
    }

    public void GoBack()
    {
        if (history.Count == 0) return;
        CurrentState?.ExitState(this);
        UIManager.HideAllPanels();
        CurrentState = history.Pop();
        CurrentState.EnterState(this);
    }

    public void GoToRoot(IUIState rootState)
    {
        CurrentState?.ExitState(this);
        history.Clear();
        UIManager.HideAllPanels();
        CurrentState = rootState;
        CurrentState.EnterState(this);
    }

    public void Tick() => CurrentState?.UpdateState(this);
}
```

- **`ChangeState`** — forward navigation. Pushes the state you're leaving onto the history stack.
- **`GoBack`** — pops the last state off the stack. Works at any depth (HUD → A → B → C, four `GoBack()` calls walk all the way back to HUD).
- **`GoToRoot`** — hard reset, clears the whole stack. Use for things like an Escape key that bails out of a deep menu entirely, distinct from a single Back step.

### `UIManager`
The "controller" in this pattern. Holds panel references, context data, cached state instances, and the public "doorway" methods the rest of the game calls into.

```csharp
public class UIManager : MonoBehaviour
{
    private UIStateMachine stateMachine;

    [Header("UI Panels")]
    public GameObject patientActionPanel;
    public GameObject stationSelectPanel;
    // add new panel references here as you build new screens

    // Context data — set right before a transition, read by the state's EnterState
    [HideInInspector] public PatientController contextPatient;
    [HideInInspector] public PlayerController contextPlayer;
    [HideInInspector] public List<HospitalStation> contextStations;

    // Cached states
    public HUDState hudState { get; private set; }
    public PatientActionUIState patientActionUIState { get; private set; }
    public StationSelectUIState stationSelectUIState { get; private set; }

    private void Awake()
    {
        hudState = new HUDState();
        patientActionUIState = new PatientActionUIState();
        stationSelectUIState = new StationSelectUIState();
        stateMachine = new UIStateMachine(this, hudState);
    }

    public void UpdateUI() => stateMachine?.Tick();

    // === Doorways — one per screen ===
    public void OpenPatientActions(PatientController patient, PlayerController player)
    {
        contextPatient = patient;
        contextPlayer = player;
        stateMachine.ChangeState(patientActionUIState);
    }

    public void OpenStationSelect(PatientController patient, List<HospitalStation> stations)
    {
        contextPatient = patient;
        contextStations = stations;
        stateMachine.ChangeState(stationSelectUIState);
    }

    public void GoBack() => stateMachine.GoBack();
    public void CloseUI() => stateMachine.GoToRoot(hudState);

    public void HideAllPanels()
    {
        if (patientActionPanel != null) patientActionPanel.SetActive(false);
        if (stationSelectPanel != null) stationSelectPanel.SetActive(false);
        // add new panel here too
    }
}
```

### Concrete states
Stateless. Read context off `UIManager`, activate their panel, tell the matching panel script to populate itself.

```csharp
public class PatientActionUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.patientActionPanel == null) return;

        manager.patientActionPanel.SetActive(true);
        manager.patientActionPanel.GetComponent<PatientActionUI>()
            ?.Show(manager.contextPatient, manager.contextPlayer);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}
```
`StationSelectUIState` follows the identical shape, reading `contextPatient` / `contextStations` instead.

### Panel scripts (e.g. `PatientActionUI`, `StationSelectUI`)
MonoBehaviours sitting on the actual panel GameObject. They:
1. Get a `Show(...)` call from their state's `EnterState`.
2. Spawn **content buttons** dynamically (Examine, station options) since those vary per patient/case.
3. Call back into `UIManager`'s doorway methods when a content button is pressed (e.g. `uiManager.OpenStationSelect(...)`).

They do **not** spawn a Back button — that's handled separately (see below).

### `UIBackButton` (navigation, not content)
A small reusable component, one per panel, wired entirely in the Inspector — no code generation.

```csharp
public class UIBackButton : MonoBehaviour
{
    [SerializeField] private Button backButton;
    [SerializeField] private UIManager uiManager;

    private void OnEnable()  => backButton.onClick.AddListener(HandleBack);
    private void OnDisable() => backButton.onClick.RemoveListener(HandleBack);
    private void HandleBack() => uiManager.GoBack();
}
```
Because it lives **inside** the panel, `HideAllPanels()` deactivating the panel automatically disables the button (`OnDisable` unsubscribes), and reactivating it later re-subscribes (`OnEnable`) — no manual lifecycle management needed.

---

## 3. Data Flow, Start to Finish

Example: player interacts with a patient, opens the action menu, picks "Send to Station."

```
PatientInteract.Interact()
    → uiManager.OpenPatientActions(patient, player)
        → sets manager.contextPatient / contextPlayer
        → stateMachine.ChangeState(patientActionUIState)
            → pushes HUDState onto history
            → HideAllPanels()
            → PatientActionUIState.EnterState()
                → activates patientActionPanel
                → PatientActionUI.Show(contextPatient, contextPlayer)
                    → spawns "Examine" / "Send to Station" buttons

Player clicks "Send to Station"
    → PatientActionUI.OnSendToStationSelected()
        → uiManager.OpenStationSelect(patient, stations)
            → sets manager.contextStations
            → stateMachine.ChangeState(stationSelectUIState)
                → pushes PatientActionUIState onto history
                → HideAllPanels()
                → StationSelectUIState.EnterState()
                    → activates stationSelectPanel
                    → StationSelectUI.Show(contextPatient, contextStations)

Player clicks the panel's Back button
    → UIBackButton.HandleBack()
        → uiManager.GoBack()
            → stateMachine.GoBack()
                → pops PatientActionUIState off history
                → HideAllPanels()
                → PatientActionUIState.EnterState() runs again
```

Note that stepping back into `PatientActionUIState` re-runs its `EnterState`, which re-reads `manager.contextPatient` / `contextPlayer` — those weren't cleared, so the panel repopulates correctly without needing to cache its own copy of "what was I showing before."

---

## 4. Checklist — Adding a New Screen

Every new panel (inventory, lab results, chart view, whatever comes next) follows the same recipe:

1. **Add a panel reference** to `UIManager` (`public GameObject newPanel;`) and add it to `HideAllPanels()`.
2. **Add context fields** to `UIManager` if the new screen needs data it doesn't already have (e.g. `contextLabResult`).
3. **Write the state class** (`NewScreenUIState : IUIState`) — copy the shape of `PatientActionUIState`, swap in the new panel and context fields.
4. **Cache the state instance** on `UIManager` and instantiate it in `Awake()`.
5. **Write the doorway method** on `UIManager` (`OpenNewScreen(...)`) that sets context and calls `stateMachine.ChangeState(newScreenUIState)`.
6. **Write the panel script** (`NewScreenUI : MonoBehaviour`) with a `Show(...)` method that spawns whatever content buttons are needed.
7. **Drop a Back button + `UIBackButton` component** into the panel in the Editor, wire its two fields (the Button, the UIManager). No code needed.

That's it — no new patterns to invent, no constructor arguments, no manual panel-hiding calls scattered around.

---

## 5. Design Decisions & Gotchas

- **Why context fields instead of constructor args?** Keeps states as reusable singletons (matches Player/Patient machines) instead of `new`-ing up a fresh state object per transition — cheaper, and consistent with the rest of the codebase.
- **`ChangeState` vs `GoBack`** — `ChangeState` always pushes onto history; `GoBack` never pushes (it's popping, not advancing). Don't call `ChangeState` for a Back button or you'll create a loop that grows the stack instead of shrinking it.
- **`GoToRoot` clears history entirely** — use it for a hard "close everything" action (e.g. Escape key), not for a normal Back button.
- **Content buttons vs the Back button are handled differently on purpose.** Content buttons (Examine, station options, future list items) vary per-case, so they're spawned in code from `Show()`. The Back button is structural — identical behavior on every panel — so it's a serialized Inspector reference instead. This split keeps panel scripts from re-implementing navigation logic every time.
- **Panels must live under `HideAllPanels()`.** Forgetting to add a new panel there means two panels can end up visible simultaneously.
- **Context fields aren't cleared on `GoBack`.** This is intentional — stepping back into a previous state needs the same data it had before. If a screen's data becomes stale between visits (e.g. patient state changed while a submenu was open), that's the one place you'd need extra logic — e.g. having `Show()` re-fetch live data (like `PatientActionUI` already does with `patient.GetComponent<PatientInteract>()`) rather than trusting a snapshot.
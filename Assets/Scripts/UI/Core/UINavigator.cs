using UnityEngine;
using System.Collections.Generic;
using System.Linq;


public class UINavigator : MonoBehaviour
{
    [System.Serializable]
    public struct ScreenBinding
    {
        public string screenId;
        public GameObject screenObject; // must have a component implementing IUIScreen
    }

    [SerializeField] private List<ScreenBinding> screenBindings;

    private Dictionary<string, GameObject> screensById;
    private Stack<GameObject> history = new Stack<GameObject>();
    private GameObject currentScreenObject;

    public PatientController ContextPatient { get; private set; }
    public PlayerController ContextPlayer { get; private set; }
    public bool IsOpen => currentScreenObject != null;

    public event System.Action OnClosed;


    private void Awake()
    {
        screensById = new Dictionary<string, GameObject>();
        foreach (var binding in screenBindings)
        {
            if (binding.screenObject == null)
            {
                Debug.LogError($"[UINavigator] Screen binding '{binding.screenId}' has no GameObject assigned.");
                continue;
            }
            screensById[binding.screenId] = binding.screenObject;
            binding.screenObject.SetActive(false);
        }
    }

    /// Sets the patient/player this navigation session concerns. Only call at the TOP of a flow
    /// (e.g. OpenPatientActions) — nested pushes inherit it, which is what makes proximity
    /// auto-close correctly cover every screen in the flow, not just the first one.
    public void SetContext(PatientController patient, PlayerController player)
    {
        ContextPatient = patient;
        ContextPlayer = player;
    }

    public void Push(string screenId, object request)
    {
        if (!screensById.TryGetValue(screenId, out var screenObj))
        {
            Debug.LogError($"[UINavigator] No screen registered for id '{screenId}'");
            return;
        }

        if (currentScreenObject != null)
        {
            history.Push(currentScreenObject);
            currentScreenObject.SetActive(false);
            currentScreenObject.GetComponent<IUIScreen>()?.Exit();
        }

        currentScreenObject = screenObj;
        screenObj.SetActive(true);
        screenObj.GetComponent<IUIScreen>().Enter(this, request);
    }

    public void Back()
    {
        if (currentScreenObject != null)
        {
            currentScreenObject.SetActive(false);
            currentScreenObject.GetComponent<IUIScreen>()?.Exit();
        }

        if (history.Count == 0)
        {
            currentScreenObject = null;
            OnClosed?.Invoke(); // NEW
            return;
        }

        currentScreenObject = history.Pop();
        currentScreenObject.SetActive(true);
    }

    public void Replace(string screenId, object request)
    {
        if (!screensById.TryGetValue(screenId, out var screenObj))
        {
            Debug.LogError($"[UINavigator] No screen registered for id '{screenId}'");
            return;
        }
        if (currentScreenObject != null)
        {
            currentScreenObject.GetComponent<IUIScreen>()?.Exit();
            if (currentScreenObject != screenObj)
                currentScreenObject.SetActive(false);
        }
        currentScreenObject = screenObj;
        screenObj.SetActive(true);
        screenObj.GetComponent<IUIScreen>().Enter(this, request);
    }

    public void CloseAll()
    {
        if (currentScreenObject != null)
        {
            currentScreenObject.SetActive(false);
            currentScreenObject.GetComponent<IUIScreen>()?.Exit();
        }
        currentScreenObject = null;
        history.Clear();
        ContextPatient = null;
        ContextPlayer = null;
        OnClosed?.Invoke(); // NEW
    }
}
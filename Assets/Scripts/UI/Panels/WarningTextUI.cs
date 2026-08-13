using UnityEngine;
using TMPro;
using System.Collections;

public class WarningUI : MonoBehaviour
{
    // This allows any script in the game to call WarningUI.Instance.ShowWarning("text")
    public static WarningUI Instance { get; private set; }

    [Header("UI Reference")]
    [Tooltip("Drag a TextMeshProUGUI element here")]
    [SerializeField] private TextMeshProUGUI warningText;

    [Header("Settings")]
    [Tooltip("How long the warning stays on screen")]
    [SerializeField] private float displayDuration = 2.0f; 

    private void Awake()
    {
        // Set up the static instance
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Make sure it starts hidden
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Call this from anywhere to show a warning!
    /// </summary>
    public void ShowWarning(string message)
    {
        // Stop any existing warning so they don't overlap weirdly
        StopAllCoroutines();
        StartCoroutine(ShowWarningRoutine(message));
    }

    private IEnumerator ShowWarningRoutine(string message)
    {
        // Show the text
        warningText.text = message;
        warningText.gameObject.SetActive(true);

        // Wait for the duration
        yield return new WaitForSeconds(displayDuration);

        // Hide the text
        warningText.gameObject.SetActive(false);
    }
}
using UnityEngine;
using TMPro;
using System.Collections;

public interface IWarningPresenter
{
    void ShowWarning(string message);
}

// Same MonoBehaviour as before, minus the static Instance. Wired by
// GameBootstrapper via a serialized field, so it's just a normal component now.
public class WarningUI : MonoBehaviour, IWarningPresenter
{
    [SerializeField] private TextMeshProUGUI warningText;
    [SerializeField] private float displayDuration = 2.0f;

    private void Start()
    {
        if (warningText != null) warningText.gameObject.SetActive(false);
    }

    public void ShowWarning(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowWarningRoutine(message));
    }

    private IEnumerator ShowWarningRoutine(string message)
    {
        warningText.text = message;
        warningText.gameObject.SetActive(true);
        yield return new WaitForSeconds(displayDuration);
        warningText.gameObject.SetActive(false);
    }
}

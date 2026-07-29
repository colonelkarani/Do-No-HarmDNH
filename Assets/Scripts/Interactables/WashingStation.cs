using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WashingStation : MonoBehaviour, IInteractable
{
    public int WashHandsDuration = 10;
    public Slider WashingIndicator;
    [SerializeField] private PlayerController playerController;

    private void Awake()
    {
    WashingIndicator.maxValue =100;
    WashingIndicator.minValue = 0;
    WashingIndicator.gameObject.SetActive(false);
    }

    public void Interact()
    {
        StartCoroutine(WashHandsCoroutine(WashHandsDuration));       
    }

    private IEnumerator WashHandsCoroutine(int duration)
    {
        Debug.Log("I am washing my hands");
        WashingIndicator.gameObject.SetActive(true);
        playerController.TransitionToState(playerController.washingHandsState);
        float elapsed = 0;
        while (elapsed<duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed/duration)*100;
            WashingIndicator.value = progress;
            yield return null;
        }
        WashingIndicator.value = 100;
        playerController.TransitionToState(playerController.idleState);
        WashingIndicator.gameObject.SetActive(false);

    }


    public string GetInteractPrompt()
    {
        return "Press E to wash hands";
    }
}

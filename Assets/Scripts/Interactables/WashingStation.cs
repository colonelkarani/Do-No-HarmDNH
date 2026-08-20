using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WashingStation : MonoBehaviour, IInteractable
{
    public int WashHandsDuration = 10;
    public Slider WashingIndicator;

    private void Awake()
    {
    WashingIndicator.maxValue =100;
    WashingIndicator.minValue = 0;
    WashingIndicator.gameObject.SetActive(false);
    }

    public void Interact(PlayerController player)
    {
        StartCoroutine(WashHandsCoroutine(player, WashHandsDuration));       
    }

    private IEnumerator WashHandsCoroutine(PlayerController player, int duration)
    {
        Debug.Log("I am washing my hands");
        WashingIndicator.gameObject.SetActive(true);
        player.TransitionToState(player.washingHandsState);
        float elapsed = 0;
        while (elapsed<duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed/duration)*100;
            WashingIndicator.value = progress;
            yield return null;
        }
        WashingIndicator.value = 100;
        player.TransitionToState(player.idleState);
        WashingIndicator.gameObject.SetActive(false);

    }


    public string GetInteractPrompt(PlayerController player)
    {
        return "Press E to wash hands";
    }
}

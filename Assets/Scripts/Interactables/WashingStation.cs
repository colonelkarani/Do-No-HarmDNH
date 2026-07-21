using UnityEngine;
using System.Collections;

public class WashingStation : MonoBehaviour, IInteractable
{
    public float WashHandsDuration = 10;
    public void Interact()
    {
        StartCoroutine(WashHandsCoroutine(WashHandsDuration));       
    }

    private IEnumerator WashHandsCoroutine(float duration)
    {
        float halfway = Mathf.RoundToInt(duration/2);
        Debug.Log("I am starting to wash my hands");
        yield return new WaitForSeconds(halfway);
        Debug.Log("I am halfway washing my hands");
        yield return new WaitForSeconds(duration);
        Debug.Log("I am done washing my hands.🥳");
    }



    public string GetInteractPrompt()
    {
        return "Press E to wash hands";
    }
}

using UnityEngine;

public class GreenBox : MonoBehaviour, IInteractable
{
public void Interact()
	{
    Debug.Log("Hello,\nMy name is GreenBox");
    }
public string GetInteractPrompt()
    {
        return "Say hello to GreenBox";
    }
}

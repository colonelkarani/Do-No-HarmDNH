using UnityEngine;

public class BlackBox : MonoBehaviour, IInteractable
{
public void Interact()
	{
    Debug.Log("Hello,\nMy name is Blackbox");
    }
public string GetInteractPrompt()
    {
        return "Say hello to blackbox";
    }
}

using UnityEngine;

public class RedBox : MonoBehaviour, IInteractable
{
public void Interact()
	{
    Debug.Log("Hello,\nMy name is RedBox");
    }
public string GetInteractPrompt()
    {
        return "Say hello to RedBox";
    }
}

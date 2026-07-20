using UnityEngine;

public class BlueBox : MonoBehaviour, IInteractable
{
public void Interact()
	{
    Debug.Log("Hello,\nMy name is BlueBox");
    }
public string GetInteractPrompt()
    {
        return "Say hello to BlueBox";
    }
}

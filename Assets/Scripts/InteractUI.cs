using UnityEngine;

public class InteractUI:MonoBehaviour
{

[SerializeField] private GameObject UIContainer;

public void Show()
{
UIContainer.SetActive(true);
}

public void Hide()
{
UIContainer.SetActive(false);
}
}

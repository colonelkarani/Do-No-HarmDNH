using UnityEngine;
using UnityEngine.UI;

public class UIBackButton : MonoBehaviour
{
    [SerializeField] private Button backButton;
    private UINavigator navigator;

    private void Start()
    {
        navigator = GetComponentInParent<UINavigator>();
    }

    private void OnEnable()
    {
        if (backButton != null)
            backButton.onClick.AddListener(HandleBack);
    }

    private void OnDisable()
    {
        if (backButton != null)
            backButton.onClick.RemoveListener(HandleBack);
    }

    private void HandleBack() => navigator.Back();
}
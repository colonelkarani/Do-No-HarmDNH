using UnityEngine;
using UnityEngine.UI;

public class UIBackButton : MonoBehaviour
{
    [SerializeField] private Button backButton;
    [SerializeField] private UIManager uiManager;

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

    private void HandleBack() => uiManager.GoBack();
}
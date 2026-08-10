using UnityEngine;
using UnityEngine.UI;

public enum TabletTab { History, Exam, Labs, Imaging }

public class TabletTabButton : MonoBehaviour
{
    public TabletTab tab;
    [SerializeField] private Button button;

    private TabletViewer tabletViewer;

    public void Initialize(TabletViewer viewer)
    {
        tabletViewer = viewer;
        if (button == null) button = GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => tabletViewer.SwitchTab(tab));
    }
}
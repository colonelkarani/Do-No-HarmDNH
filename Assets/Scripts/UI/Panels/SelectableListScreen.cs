using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class ListOption
{
    public string Label;
    public bool Interactable = true;
    public Action OnSelected;
}

public class ListScreenRequest
{
    public string Title;
    public List<ListOption> Options;
}

public class SelectableListScreen : MonoBehaviour, IUIScreen
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;

    public void Enter(UINavigator navigator, object requestObj)
    {
        var request = requestObj as ListScreenRequest;
        if (request == null)
        {
            Debug.LogError($"{name}: SelectableListScreen received a request of the wrong type.");
            return;
        }

        if (titleText != null) titleText.text = request.Title;
        ClearButtons();

        foreach (var option in request.Options)
            SpawnButton(option);

        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }

    public void Exit() { }

    private void SpawnButton(ListOption option)
    {
        GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);
        var label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null) label.text = option.Label;

        Button btn = buttonObj.GetComponent<Button>();
        btn.interactable = option.Interactable;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => option.OnSelected?.Invoke());
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }
}
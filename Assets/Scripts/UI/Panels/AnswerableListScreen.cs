using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class AnswerResult
{
    public string ChartNote;
    public string SpokenAnswer;
    public bool IsPositive;
}

public class AnswerableOption
{
    public string Label;
    public int IndentLevel;
    public bool Interactable = true;
    public bool AlreadyAnswered;
    public bool HasSavedEntry;
    public bool SavedWasPositive;

    public Func<AnswerResult> Resolve;
    public Action<AnswerResult, bool> SavePositiveOrNegative; // (result, isPositive)
    public Func<AnswerResult, List<AnswerableOption>> BuildFollowUps; // null = no follow-ups
}

public class AnswerableListRequest
{
    public string Title;
    public List<AnswerableOption> Options;
}

public class AnswerableListScreen : MonoBehaviour, IUIScreen
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private GameObject answerEntryPrefab;
    [SerializeField] private int indentPerLevelPx = 24;

    public void Enter(UINavigator navigator, object requestObj)
    {
        var request = requestObj as AnswerableListRequest;
        if (request == null)
        {
            Debug.LogError($"{name}: AnswerableListScreen received a request of the wrong type.");
            return;
        }

        if (titleText != null) titleText.text = request.Title;
        ClearButtons();

        foreach (var option in request.Options)
            SpawnOptionButton(option, -1);

        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }

    public void Exit() { }

    private void SpawnOptionButton(AnswerableOption option, int siblingIndex)
    {
        GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);
        if (siblingIndex >= 0) buttonObj.transform.SetSiblingIndex(siblingIndex);

        var label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null) label.text = $"<indent={option.IndentLevel * indentPerLevelPx}px>{option.Label}";

        Button btn = buttonObj.GetComponent<Button>();
        btn.interactable = option.Interactable;   // ← new
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => ResolveOption(option, buttonObj, btn));

        if (option.AlreadyAnswered)
            ResolveOption(option, buttonObj, btn);
    }

    private void ResolveOption(AnswerableOption option, GameObject buttonObj, Button btn)
    {
        btn.interactable = false;
        AnswerResult result = option.Resolve();

        GameObject answerObj = Instantiate(answerEntryPrefab, buttonContainer);
        answerObj.transform.SetSiblingIndex(buttonObj.transform.GetSiblingIndex() + 1);

        var answerLabel = answerObj.GetComponentInChildren<TextMeshProUGUI>();
        if (answerLabel != null)
            answerLabel.text = $"<indent={(option.IndentLevel + 1) * indentPerLevelPx}px><i>{result.SpokenAnswer}</i>";

        Transform buttonHolder = answerObj.transform.Find("ButtonContainer");
        Button addPositiveBtn = buttonHolder?.Find("AddPositiveBtn")?.GetComponent<Button>();
        Button addNegativeBtn = buttonHolder?.Find("AddNegativeBtn")?.GetComponent<Button>();

        if (option.HasSavedEntry)
        {
            if (addPositiveBtn != null) addPositiveBtn.interactable = !option.SavedWasPositive;
            if (addNegativeBtn != null) addNegativeBtn.interactable = option.SavedWasPositive;
        }

        if (addPositiveBtn != null)
        {
            addPositiveBtn.onClick.RemoveAllListeners();
            addPositiveBtn.onClick.AddListener(() =>
            {
                option.SavePositiveOrNegative(result, true);
                addPositiveBtn.interactable = false;
                if (addNegativeBtn != null) addNegativeBtn.interactable = true;
            });
        }

        if (addNegativeBtn != null)
        {
            addNegativeBtn.onClick.RemoveAllListeners();
            addNegativeBtn.onClick.AddListener(() =>
            {
                option.SavePositiveOrNegative(result, false);
                addNegativeBtn.interactable = false;
                if (addPositiveBtn != null) addPositiveBtn.interactable = true;
            });
        }

        if (option.BuildFollowUps != null)
        {
            var followUps = option.BuildFollowUps(result);
            int insertIndex = answerObj.transform.GetSiblingIndex() + 1;
            foreach (var followUp in followUps)
            {
                SpawnOptionButton(followUp, insertIndex);
                insertIndex++;
            }
        }
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }
}
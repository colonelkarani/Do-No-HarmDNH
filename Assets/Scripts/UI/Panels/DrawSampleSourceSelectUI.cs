using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Text.RegularExpressions;

public class DrawSampleSourceSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    private PatientController currentPatient;
    private PlayerInventory playerInventory;
    private UIManager uiManager;

    private void Awake()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    public void Show(PatientController patient, PlayerInventory inventory, UIManager manager)
    {
        currentPatient = patient;
        playerInventory = inventory;
        uiManager = manager;

        if (titleText != null) titleText.text = "Draw Sample — Select Source";

        ClearButtons();

        foreach (SampleSourceType source in Enum.GetValues(typeof(SampleSourceType)))
        {
            SampleSourceType captured = source;

            GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);
            TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = FormatEnumName(captured.ToString());

            Button btn = buttonObj.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnSourceChosen(captured));
        }

        panelRoot.SetActive(true);
    }

    private void OnSourceChosen(SampleSourceType source)
    {
        uiManager.OpenDrawSamplePanels(currentPatient, playerInventory, source);
    }

    public void Hide()
    {
        currentPatient = null;
        playerInventory = null;
        uiManager = null;
        ClearButtons();
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }

    private string FormatEnumName(string rawName) => Regex.Replace(rawName, "([a-z])([A-Z])", "$1 $2");
}
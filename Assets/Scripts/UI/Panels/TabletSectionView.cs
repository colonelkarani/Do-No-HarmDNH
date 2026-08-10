using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TabletSectionView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI sectionText;
    [SerializeField] private Image resultImage; // only used by the Imaging variant — leave null on the others

    [SerializeField] private ScrollRect scrollRect; // for resetting scroll position on tab switch

    public void SetText(string text)
    {
        if (sectionText != null)
            sectionText.text = text;
    }

    public void SetImage(Sprite sprite)
    {
        if (resultImage == null) return;

        resultImage.sprite = sprite;
        resultImage.gameObject.SetActive(sprite != null);
    }

    public void ClearImage()
    {
        if (resultImage == null) return;
        resultImage.sprite = null;
        resultImage.gameObject.SetActive(false);
    }

    public void ResetScroll()
    {
        if (scrollRect != null)
            scrollRect.verticalNormalizedPosition = 1f; // top
    }
}
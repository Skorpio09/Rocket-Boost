using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonColorOnSelect : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [Header("Text Reference")]
    public TMP_Text buttonText;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color highlightedColor = Color.yellow;

    void Awake()
    {
        if (buttonText == null)
            buttonText = GetComponentInChildren<TMP_Text>();

        if (buttonText != null)
            buttonText.color = normalColor;
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (buttonText != null)
            buttonText.color = highlightedColor;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (buttonText != null)
            buttonText.color = normalColor;
    }

    void OnEnable()
    {
        if (buttonText != null)
            buttonText.color = normalColor;
    }
}

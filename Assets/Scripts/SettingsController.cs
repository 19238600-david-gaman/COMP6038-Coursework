using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsController : MonoBehaviour
{
    public GameObject settingsPanel;
    public CaptionController captionController;
    public TMP_Text captionText;
    public RectTransform captionLine;
    public Image captionBackground;

    public float smallSize = 28f;
    public float mediumSize = 36f;
    public float largeSize = 48f;

    public float topY = 750f;
    public float bottomY = -750f;

        private void Start()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void SetTextSize(int index)
    {
        if (index == 0) captionText.fontSize = smallSize;
        else if (index == 1) captionText.fontSize = mediumSize;
        else captionText.fontSize = largeSize;
    }

    public void SetPosition(int index)
    {
        Vector2 position = captionLine.anchoredPosition;
        position.y = index == 0 ? topY : bottomY;
        captionLine.anchoredPosition = position;
    }

    public void SetBackground(bool on)
    {
        captionBackground.enabled = on;
    }

    public void SetOpacity(float value)
    {
        Color colour = captionBackground.color;
        colour.a = value;
        captionBackground.color = colour;
    }

    public void SetProfanityFilter(bool on)
    {
        captionController.filterProfanity = on;
    }

    public void SetLanguage(int index)
    {
        captionController.SetLanguage(index);
    }
}
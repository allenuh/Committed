using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectUITheme : MonoBehaviour
{
    private static readonly Color BackgroundColor = new Color(0.039f, 0.055f, 0.078f, 1f);
    private static readonly Color PanelColor = new Color(0.067f, 0.094f, 0.153f, 0.92f);
    private static readonly Color ButtonNormal = new Color(0.1f, 0.1f, 0.18f, 1f);
    private static readonly Color ButtonHover = new Color(0.15f, 0.196f, 0.22f, 1f);
    private static readonly Color ButtonPressed = new Color(0.08f, 0.08f, 0.14f, 1f);
    private static readonly Color AccentColor = new Color(0.31f, 0.765f, 0.969f, 1f);
    private static readonly Color TextPrimary = Color.white;
    private static readonly Color TextSecondary = new Color(0.69f, 0.745f, 0.773f, 1f);

    private void Awake()
    {
        ApplyCameraBackground();
        ThemeAllPanels();
        ThemeAllButtons();
        ThemeAllText();
    }

    private void ApplyCameraBackground()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = BackgroundColor;
        }
    }

    private void ThemeAllPanels()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        Image canvasBg = canvas.GetComponent<Image>();
        if (canvasBg != null)
        {
            canvasBg.color = BackgroundColor;
        }

        Image[] panels = canvas.GetComponentsInChildren<Image>(true);
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i].GetComponent<Button>() != null)
            {
                continue;
            }

            string objName = panels[i].gameObject.name.ToLower();
            if (objName.Contains("panel") || objName.Contains("background") || objName.Contains("bg"))
            {
                panels[i].color = PanelColor;
            }
        }
    }

    private void ThemeAllButtons()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);
        for (int i = 0; i < buttons.Length; i++)
        {
            Image buttonImage = buttons[i].GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.color = ButtonNormal;
            }

            ColorBlock colors = buttons[i].colors;
            colors.normalColor = ButtonNormal;
            colors.highlightedColor = ButtonHover;
            colors.pressedColor = ButtonPressed;
            colors.disabledColor = new Color(ButtonNormal.r * 0.5f, ButtonNormal.g * 0.5f, ButtonNormal.b * 0.5f, 0.6f);
            colors.colorMultiplier = 1f;
            buttons[i].colors = colors;

            TMP_Text buttonText = buttons[i].GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                buttonText.color = AccentColor;
            }
        }
    }

    private void ThemeAllText()
    {
        TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
        for (int i = 0; i < allTexts.Length; i++)
        {
            if (allTexts[i].GetComponentInParent<Button>() != null)
            {
                continue;
            }

            string objName = allTexts[i].gameObject.name.ToLower();
            if (objName.Contains("title") || objName.Contains("header"))
            {
                allTexts[i].color = AccentColor;
            }
            else if (objName.Contains("description") || objName.Contains("desc") || objName.Contains("sub"))
            {
                allTexts[i].color = TextSecondary;
            }
            else
            {
                allTexts[i].color = TextPrimary;
            }
        }
    }
}

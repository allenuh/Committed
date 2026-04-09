using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectUITheme : MonoBehaviour
{
    private static readonly Color BackgroundColor = new Color(0.02f, 0.03f, 0.06f, 1f);
    private static readonly Color PanelColor = new Color(0.04f, 0.06f, 0.12f, 0.88f);
    private static readonly Color ButtonNormal = new Color(0.08f, 0.1f, 0.18f, 1f);
    private static readonly Color ButtonHover = new Color(0.12f, 0.16f, 0.24f, 1f);
    private static readonly Color ButtonPressed = new Color(0.05f, 0.06f, 0.12f, 1f);
    private static readonly Color ButtonCompleted = new Color(0.06f, 0.14f, 0.08f, 1f);
    private static readonly Color ButtonLocked = new Color(0.08f, 0.08f, 0.1f, 0.6f);
    private static readonly Color AccentColor = new Color(0.31f, 0.765f, 0.969f, 1f);
    private static readonly Color CompletedColor = new Color(0.4f, 0.9f, 0.5f, 1f);
    private static readonly Color LockedTextColor = new Color(0.4f, 0.4f, 0.45f, 1f);
    private static readonly Color TextPrimary = Color.white;
    private static readonly Color TextSecondary = new Color(0.69f, 0.745f, 0.773f, 1f);

    private Canvas rootCanvas;
    private Sprite bgSprite;

    private void Awake()
    {
        rootCanvas = FindFirstObjectByType<Canvas>();
        bgSprite = LoadSprite("BattleUI/BackgroundStreet");

        ApplyCameraBackground();
        CreateBackground();
        CreateTitleHeader();
        CreateBackButton();
        ThemeAllPanels();
        ThemeLevelButtons();
        ThemeRemainingText();
    }

    private static Sprite LoadSprite(string resourcePath)
    {
        Sprite direct = Resources.Load<Sprite>(resourcePath);
        if (direct != null) return direct;

        Sprite[] all = Resources.LoadAll<Sprite>(resourcePath);
        if (all != null && all.Length > 0) return all[0];

        Texture2D tex = Resources.Load<Texture2D>(resourcePath);
        if (tex == null) return null;
        if (!tex.isReadable) return null;

        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
    }

    private void ApplyCameraBackground()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = Color.black;
        }
    }

    private void CreateBackground()
    {
        if (rootCanvas == null || bgSprite == null) return;

        GameObject bgGo = new GameObject("LevelSelectBackground", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bgGo.transform.SetParent(rootCanvas.transform, false);
        bgGo.transform.SetAsFirstSibling();

        RectTransform r = bgGo.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;

        Image img = bgGo.GetComponent<Image>();
        img.sprite = bgSprite;
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.color = new Color(0.35f, 0.35f, 0.4f, 1f);
        img.raycastTarget = false;
    }

    private void CreateTitleHeader()
    {
        if (rootCanvas == null) return;

        GameObject titleGo = new GameObject("GameTitle", typeof(RectTransform), typeof(CanvasRenderer));
        titleGo.transform.SetParent(rootCanvas.transform, false);

        RectTransform r = titleGo.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 1f);
        r.anchorMax = new Vector2(0.5f, 1f);
        r.anchoredPosition = new Vector2(0, -45);
        r.sizeDelta = new Vector2(600, 60);

        TextMeshProUGUI titleText = titleGo.AddComponent<TextMeshProUGUI>();
        titleText.text = "COMMITTED";
        titleText.fontSize = 42;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = AccentColor;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.raycastTarget = false;

        GameObject subtitleGo = new GameObject("Subtitle", typeof(RectTransform), typeof(CanvasRenderer));
        subtitleGo.transform.SetParent(rootCanvas.transform, false);

        RectTransform sr = subtitleGo.GetComponent<RectTransform>();
        sr.anchorMin = new Vector2(0.5f, 1f);
        sr.anchorMax = new Vector2(0.5f, 1f);
        sr.anchoredPosition = new Vector2(0, -80);
        sr.sizeDelta = new Vector2(400, 30);

        TextMeshProUGUI subText = subtitleGo.AddComponent<TextMeshProUGUI>();
        subText.text = "SELECT MISSION";
        subText.fontSize = 18;
        subText.fontStyle = FontStyles.Normal;
        subText.color = TextSecondary;
        subText.alignment = TextAlignmentOptions.Center;
        subText.raycastTarget = false;
    }

    private void CreateBackButton()
    {
        if (rootCanvas == null) return;

        GameObject btnGo = new GameObject("BackButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnGo.transform.SetParent(rootCanvas.transform, false);

        RectTransform r = btnGo.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0f, 1f);
        r.anchorMax = new Vector2(0f, 1f);
        r.anchoredPosition = new Vector2(70, -45);
        r.sizeDelta = new Vector2(100, 40);

        Image btnImage = btnGo.GetComponent<Image>();
        btnImage.color = Color.white;

        Button btn = btnGo.GetComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = ButtonNormal;
        colors.highlightedColor = ButtonHover;
        colors.pressedColor = ButtonPressed;
        colors.colorMultiplier = 1f;
        btn.colors = colors;
        btn.targetGraphic = btnImage;
        btn.onClick.AddListener(() => SceneManager.LoadScene("Main Menu"));

        GameObject textGo = new GameObject("BackLabel", typeof(RectTransform), typeof(CanvasRenderer));
        textGo.transform.SetParent(btnGo.transform, false);

        RectTransform tr = textGo.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;

        TextMeshProUGUI label = textGo.AddComponent<TextMeshProUGUI>();
        label.text = "< BACK";
        label.fontSize = 18;
        label.fontStyle = FontStyles.Bold;
        label.color = AccentColor;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
    }

    private void ThemeAllPanels()
    {
        if (rootCanvas == null) return;

        Image[] panels = rootCanvas.GetComponentsInChildren<Image>(true);
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i].GetComponent<Button>() != null) continue;

            string objName = panels[i].gameObject.name.ToLower();
            if (objName.Contains("panel") || objName.Contains("background") || objName.Contains("bg"))
            {
                panels[i].color = PanelColor;
            }
        }
    }

    private void ThemeLevelButtons()
    {
        LevelSelectButton[] levelButtons = FindObjectsByType<LevelSelectButton>(FindObjectsSortMode.None);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            Button btn = levelButtons[i].GetComponent<Button>();
            if (btn == null) continue;

            Image btnImage = btn.GetComponent<Image>();
            bool completed = levelButtons[i].IsCompleted;
            bool unlocked = levelButtons[i].IsUnlocked;

            Color normalColor = unlocked ? (completed ? ButtonCompleted : ButtonNormal) : ButtonLocked;

            if (btnImage != null)
            {
                btnImage.color = normalColor;
            }

            ColorBlock colors = btn.colors;
            colors.normalColor = normalColor;
            colors.highlightedColor = unlocked ? ButtonHover : ButtonLocked;
            colors.pressedColor = unlocked ? ButtonPressed : ButtonLocked;
            colors.disabledColor = ButtonLocked;
            colors.colorMultiplier = 1f;
            btn.colors = colors;

            TMP_Text btnText = btn.GetComponentInChildren<TMP_Text>();
            if (btnText != null)
            {
                if (!unlocked)
                {
                    btnText.color = LockedTextColor;
                }
                else if (completed)
                {
                    btnText.color = CompletedColor;
                }
                else
                {
                    btnText.color = AccentColor;
                }
            }
        }

        Button[] allButtons = FindObjectsByType<Button>(FindObjectsSortMode.None);
        for (int i = 0; i < allButtons.Length; i++)
        {
            if (allButtons[i].GetComponent<LevelSelectButton>() != null) continue;

            Image btnImage = allButtons[i].GetComponent<Image>();
            if (btnImage != null)
            {
                btnImage.color = ButtonNormal;
            }

            ColorBlock colors = allButtons[i].colors;
            colors.normalColor = ButtonNormal;
            colors.highlightedColor = ButtonHover;
            colors.pressedColor = ButtonPressed;
            colors.disabledColor = new Color(ButtonNormal.r * 0.4f, ButtonNormal.g * 0.4f, ButtonNormal.b * 0.4f, 0.5f);
            colors.colorMultiplier = 1f;
            allButtons[i].colors = colors;

            TMP_Text btnText = allButtons[i].GetComponentInChildren<TMP_Text>();
            if (btnText != null)
            {
                btnText.color = AccentColor;
            }
        }
    }

    private void ThemeRemainingText()
    {
        TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
        for (int i = 0; i < allTexts.Length; i++)
        {
            if (allTexts[i].GetComponentInParent<Button>() != null) continue;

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

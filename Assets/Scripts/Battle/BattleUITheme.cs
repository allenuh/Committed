using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleUITheme : MonoBehaviour
{
    private static readonly Color PanelColor = new Color(0.02f, 0.03f, 0.06f, 0.72f);
    private static readonly Color PanelDarkerColor = new Color(0.01f, 0.015f, 0.04f, 0.82f);
    private static readonly Color PlayerAccent = new Color(0.31f, 0.765f, 0.969f, 1f);
    private static readonly Color EnemyAccent = new Color(1f, 0.333f, 0.333f, 1f);
    private static readonly Color HealthBarTrack = new Color(0.08f, 0.08f, 0.14f, 0.9f);
    private static readonly Color HealthBarFillRed = new Color(0.898f, 0.224f, 0.208f, 1f);
    private static readonly Color HealthBarPlayerFill = new Color(0.31f, 0.765f, 0.969f, 1f);
    private static readonly Color TextPrimary = Color.white;
    private static readonly Color TextSecondary = new Color(0.69f, 0.745f, 0.773f, 1f);
    private static readonly Color ButtonNormalColor = new Color(0.06f, 0.08f, 0.14f, 0.85f);
    private static readonly Color ButtonHoverColor = new Color(0.1f, 0.14f, 0.22f, 0.9f);
    private static readonly Color ButtonPressedColor = new Color(0.04f, 0.05f, 0.1f, 1f);
    private static readonly Color CardHighlightColor = new Color(0.31f, 0.765f, 0.969f, 0.35f);
    private static readonly Color WaitCardColor = new Color(0.08f, 0.1f, 0.18f, 0.92f);

    private readonly Dictionary<string, Image> healthBarFills = new Dictionary<string, Image>();
    private readonly Dictionary<Button, Image> cardHighlights = new Dictionary<Button, Image>();

    private Canvas rootCanvas;

    private Sprite bgSprite;
    private Sprite cardAttackSprite;
    private Sprite cardBlockSprite;
    private Sprite cardCounterSprite;
    private Sprite cardHeavyAttackSprite;
    private Sprite playerSprite;
    private Sprite enemyRobotSprite;
    private Sprite enemySmallBotSprite;
    private Sprite enemyEliteBotSprite;
    private Sprite enemyAssassinSprite;

    private AudioClip sfxCardEnter;
    private AudioClip sfxPlayCard;
    private AudioClip sfxHit;
    private AudioClip sfxArmorDamage;
    private AudioSource audioSource;

    private void Awake()
    {
        rootCanvas = FindFirstObjectByType<Canvas>();
        if (rootCanvas == null) return;

        LoadSpriteAssets();
        LoadAudioAssets();
        CreateBackground();
        ReplaceCharacterSprites();
        ThemePanels();
        ThemeHealthDisplays();
        ThemeCardButtons();
        ThemeTargetButtons();
        ThemeActionButtons();
        ThemeTimeline();
        ThemeQueuePanels();
        ThemeTurnPanel();
        ThemeEndBattlePanel();
    }

    public Image GetHealthBarFill(string key)
    {
        Image fill;
        healthBarFills.TryGetValue(key, out fill);
        return fill;
    }

    public void SetCardSelected(Button selectedCard)
    {
        foreach (var kvp in cardHighlights)
        {
            if (kvp.Value != null)
            {
                kvp.Value.enabled = kvp.Key == selectedCard;
            }
        }
    }

    public void ClearCardSelection()
    {
        foreach (var kvp in cardHighlights)
        {
            if (kvp.Value != null)
            {
                kvp.Value.enabled = false;
            }
        }
    }

    public void ShowBattleResult(Transform endPanelTransform, bool isVictory)
    {
        if (endPanelTransform == null) return;

        Image panelImage = endPanelTransform.GetComponent<Image>();
        if (panelImage != null)
        {
            panelImage.color = new Color(0f, 0f, 0f, 0.92f);
        }

        GameObject resultGo = new GameObject("BattleResultText", typeof(RectTransform), typeof(CanvasRenderer));
        resultGo.transform.SetParent(endPanelTransform, false);
        resultGo.transform.SetAsFirstSibling();

        RectTransform r = resultGo.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = new Vector2(0, 50);
        r.sizeDelta = new Vector2(500, 80);

        Color resultColor = isVictory
            ? new Color(0.4f, 0.92f, 0.5f, 1f)
            : new Color(1f, 0.3f, 0.3f, 1f);

        TextMeshProUGUI resultText = resultGo.AddComponent<TextMeshProUGUI>();
        resultText.text = isVictory ? "VICTORY" : "DEFEAT";
        resultText.fontSize = 56;
        resultText.fontStyle = FontStyles.Bold;
        resultText.color = resultColor;
        resultText.alignment = TextAlignmentOptions.Center;
        resultText.raycastTarget = false;

        TMP_Text[] existingTexts = endPanelTransform.GetComponentsInChildren<TMP_Text>(true);
        for (int i = 0; i < existingTexts.Length; i++)
        {
            if (existingTexts[i] == resultText) continue;
            existingTexts[i].color = TextSecondary;
        }

        Button[] buttons = endPanelTransform.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            Image btnImage = buttons[i].GetComponent<Image>();
            if (btnImage != null)
            {
                btnImage.color = ButtonNormalColor;
            }

            ColorBlock colors = buttons[i].colors;
            colors.normalColor = ButtonNormalColor;
            colors.highlightedColor = ButtonHoverColor;
            colors.pressedColor = ButtonPressedColor;
            colors.colorMultiplier = 1f;
            buttons[i].colors = colors;

            TMP_Text btnText = buttons[i].GetComponentInChildren<TMP_Text>();
            if (btnText != null)
            {
                btnText.color = PlayerAccent;
            }
        }
    }

    private void LoadSpriteAssets()
    {
        bgSprite = LoadSprite("BattleUI/Background");
        cardAttackSprite = LoadSprite("BattleUI/CardAttack");
        cardBlockSprite = LoadSprite("BattleUI/CardBlock");
        cardCounterSprite = LoadSprite("BattleUI/CardCounter");
        cardHeavyAttackSprite = LoadSprite("BattleUI/CardHeavyAttack");
        playerSprite = LoadSprite("BattleUI/Player");
        enemyRobotSprite = LoadSprite("BattleUI/EnemyRobot");
        enemySmallBotSprite = LoadSprite("BattleUI/EnemySmallBot");
        enemyEliteBotSprite = LoadSprite("BattleUI/EnemyEliteBot");
        enemyAssassinSprite = LoadSprite("BattleUI/EnemyAssassin");
    }

    private void LoadAudioAssets()
    {
        sfxCardEnter = Resources.Load<AudioClip>("Audio/CardEnter");
        sfxPlayCard = Resources.Load<AudioClip>("Audio/PlayCard");
        sfxHit = Resources.Load<AudioClip>("Audio/Hit");
        sfxArmorDamage = Resources.Load<AudioClip>("Audio/ArmorDamage");

        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 0.7f);
        AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 0.7f);
    }

    public void PlayCardSound()
    {
        if (audioSource != null && sfxPlayCard != null)
        {
            audioSource.PlayOneShot(sfxPlayCard, 0.5f);
        }
    }

    public void PlayHitSound()
    {
        if (audioSource != null && sfxHit != null)
        {
            audioSource.PlayOneShot(sfxHit, 0.6f);
        }
    }

    public void PlayArmorSound()
    {
        if (audioSource != null && sfxArmorDamage != null)
        {
            audioSource.PlayOneShot(sfxArmorDamage, 0.5f);
        }
    }

    public void PlayCardEnterSound()
    {
        if (audioSource != null && sfxCardEnter != null)
        {
            audioSource.PlayOneShot(sfxCardEnter, 0.4f);
        }
    }

    private static Sprite LoadSprite(string resourcePath)
    {
        Sprite direct = Resources.Load<Sprite>(resourcePath);
        if (direct != null) return direct;

        Sprite[] all = Resources.LoadAll<Sprite>(resourcePath);
        if (all != null && all.Length > 0) return all[0];

        Texture2D tex = Resources.Load<Texture2D>(resourcePath);
        if (tex == null) return null;

        if (!tex.isReadable)
        {
            Debug.LogWarning($"BattleUITheme: Texture at '{resourcePath}' is not readable. Mark as Read/Write in import settings.");
            return null;
        }

        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
    }

    private void CreateBackground()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = Color.black;
        }

        if (bgSprite == null) return;

        GameObject bgGo = new GameObject("BattleBackground", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bgGo.transform.SetParent(rootCanvas.transform, false);
        bgGo.transform.SetAsFirstSibling();

        RectTransform bgRect = bgGo.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image bgImage = bgGo.GetComponent<Image>();
        bgImage.sprite = bgSprite;
        bgImage.type = Image.Type.Simple;
        bgImage.preserveAspect = false;
        bgImage.color = new Color(0.55f, 0.55f, 0.6f, 1f);
        bgImage.raycastTarget = false;
    }

    private void ReplaceCharacterSprites()
    {
        ReplaceImageSprite("Image Player", playerSprite);
        ReplaceImageSprite("Image Enemy 1", enemyRobotSprite);
        ReplaceImageSprite("Image Enemy 2", enemySmallBotSprite);
        ReplaceImageSprite("Image Enemy 3", enemyEliteBotSprite);
    }

    private void ReplaceImageSprite(string objectName, Sprite newSprite)
    {
        if (newSprite == null) return;

        Transform target = FindInHierarchy(rootCanvas.transform, objectName);
        if (target == null) return;

        Image img = target.GetComponent<Image>();
        if (img == null) return;

        img.sprite = newSprite;
        img.type = Image.Type.Simple;
        img.preserveAspect = true;
        img.color = Color.white;
    }

    private void ThemePanels()
    {
        ApplyPanelTheme("Panel Battle", PanelColor);
        ApplyPanelTheme("Panel Attack Menu", PanelDarkerColor);
        ApplyPanelTheme("Panel Info", PanelColor);
        ApplyPanelTheme("Panel Move Options", PanelDarkerColor);
    }

    private void ThemeHealthDisplays()
    {
        CreateHealthBar("Text Player Health", "player", HealthBarPlayerFill);
        CreateHealthBar("Text Enemy 1 Health", "enemy1", HealthBarFillRed);
        CreateHealthBar("Text Enemy 2 Health", "enemy2", HealthBarFillRed);
        CreateHealthBar("Text Enemy 3 Health", "enemy3", HealthBarFillRed);

        ColorTextByName("Text Player", PlayerAccent);
        ColorTextByName("Text Player Health", TextPrimary);
        ColorTextByName("Text Enemy 1", EnemyAccent);
        ColorTextByName("Text Enemy 1 Health", TextPrimary);
        ColorTextByName("Text Enemy 2", EnemyAccent);
        ColorTextByName("Text Enemy 2 Health", TextPrimary);
        ColorTextByName("Text Enemy 3", EnemyAccent);
        ColorTextByName("Text Enemy 3 Health", TextPrimary);
    }

    private void ThemeCardButtons()
    {
        ThemeArtCard("Attack Card", cardAttackSprite);
        ThemeArtCard("Heavy Attack Card", cardHeavyAttackSprite);
        ThemeArtCard("Block Card", cardBlockSprite);
        ThemeArtCard("Counter Card", cardCounterSprite);
        ThemeWaitCard("Wait Card");
    }

    private void ThemeArtCard(string cardName, Sprite artSprite)
    {
        Transform cardTransform = FindInHierarchy(rootCanvas.transform, cardName);
        if (cardTransform == null) return;

        Button cardButton = cardTransform.GetComponent<Button>();
        Image cardImage = cardTransform.GetComponent<Image>();

        if (cardImage != null && artSprite != null)
        {
            cardImage.sprite = artSprite;
            cardImage.type = Image.Type.Simple;
            cardImage.preserveAspect = true;
            cardImage.color = Color.white;
        }

        if (cardButton != null)
        {
            ColorBlock colors = cardButton.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.85f, 0.9f, 1f, 1f);
            colors.pressedColor = new Color(0.7f, 0.7f, 0.75f, 1f);
            colors.disabledColor = new Color(0.25f, 0.25f, 0.3f, 0.6f);
            colors.colorMultiplier = 1f;
            cardButton.colors = colors;
        }

        TMP_Text existingText = cardTransform.GetComponentInChildren<TMP_Text>();
        if (existingText != null)
        {
            existingText.enabled = false;
        }

        Image highlight = CreateCardHighlight(cardTransform);
        if (cardButton != null && highlight != null)
        {
            cardHighlights[cardButton] = highlight;
        }
    }

    private void ThemeWaitCard(string cardName)
    {
        Transform cardTransform = FindInHierarchy(rootCanvas.transform, cardName);
        if (cardTransform == null) return;

        Button cardButton = cardTransform.GetComponent<Button>();
        Image cardImage = cardTransform.GetComponent<Image>();

        if (cardImage != null)
        {
            cardImage.color = WaitCardColor;
        }

        if (cardButton != null)
        {
            ColorBlock colors = cardButton.colors;
            colors.normalColor = WaitCardColor;
            colors.highlightedColor = new Color(0.12f, 0.16f, 0.26f, 1f);
            colors.pressedColor = new Color(0.05f, 0.06f, 0.12f, 1f);
            colors.disabledColor = new Color(0.1f, 0.1f, 0.15f, 0.5f);
            colors.colorMultiplier = 1f;
            cardButton.colors = colors;
        }

        TMP_Text existingText = cardTransform.GetComponentInChildren<TMP_Text>();
        if (existingText != null)
        {
            existingText.text = "WAIT";
            existingText.color = TextSecondary;
            existingText.fontSize = 22;
            existingText.fontStyle = FontStyles.Bold;
            existingText.alignment = TextAlignmentOptions.Center;
        }

        Image highlight = CreateCardHighlight(cardTransform);
        if (cardButton != null && highlight != null)
        {
            cardHighlights[cardButton] = highlight;
        }
    }

    private static Image CreateCardHighlight(Transform cardTransform)
    {
        GameObject go = new GameObject("CardHighlight", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(cardTransform, false);
        go.transform.SetAsLastSibling();

        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;

        Image img = go.GetComponent<Image>();
        img.color = CardHighlightColor;
        img.raycastTarget = false;
        img.enabled = false;
        return img;
    }

    private void ThemeTargetButtons()
    {
        ThemeButton("Button Enemy 1", EnemyAccent);
        ThemeButton("Button Enemy 2", EnemyAccent);
        ThemeButton("Button Enemy 3", EnemyAccent);
        ThemeButton("Button Player", PlayerAccent);
    }

    private void ThemeActionButtons()
    {
        ThemeButton("Button Next Turn", PlayerAccent);
        ThemeButton("Button Attack", EnemyAccent);
        ThemeButton("Button Heavy Attack", EnemyAccent);
        ThemeButton("Button Block", PlayerAccent);
        ThemeButton("Button Counter", PlayerAccent);
        ThemeButton("Button Wait", TextSecondary);
    }

    private void ThemeTimeline()
    {
        ApplyPanelTheme("Panel Timeline", PanelDarkerColor);
        ApplyPanelTheme("Panel Timeline Vertical", PanelDarkerColor);
        ColorTextByName("Text Timeline", TextSecondary);
    }

    private void ThemeQueuePanels()
    {
        ApplyPanelTheme("Panel Player Queue Info", PanelColor);
        ApplyPanelTheme("Panel Enemy 1 Queue Info", PanelColor);
        ApplyPanelTheme("Panel Enemy 2 Queue Info", PanelColor);
        ApplyPanelTheme("Panel Enemy 3 Queue Info", PanelColor);

        ColorTextByName("Text Player Queue", PlayerAccent);
        ColorTextByName("Text Enemy 1 Queue", EnemyAccent);
        ColorTextByName("Text Enemy 2 Queue", EnemyAccent);
        ColorTextByName("Text Enemy 3 Queue", EnemyAccent);
    }

    private void ThemeTurnPanel()
    {
        ApplyPanelTheme("Panel Turn", PanelColor);
        ApplyPanelTheme("Panel Turn Vertical", PanelColor);
        ApplyPanelTheme("Panel Mana", PanelDarkerColor);

        ColorTextByName("Turn Number & Status", TextPrimary);
        ColorTextByName("Text Mana Amount", PlayerAccent);

        ThemeManaIcons();
    }

    private void ThemeManaIcons()
    {
        if (rootCanvas == null) return;

        Image[] allImages = rootCanvas.GetComponentsInChildren<Image>(true);
        for (int i = 0; i < allImages.Length; i++)
        {
            if (allImages[i].name.StartsWith("Image Mana"))
            {
                allImages[i].color = PlayerAccent;
            }
        }
    }

    private void ThemeEndBattlePanel()
    {
        Transform endPanel = FindInHierarchy(rootCanvas.transform, "EndBattlePanel");
        if (endPanel == null)
        {
            endPanel = FindInHierarchy(rootCanvas.transform, "End Battle Panel");
        }

        if (endPanel == null) return;

        Image panelImage = endPanel.GetComponent<Image>();
        if (panelImage != null)
        {
            panelImage.color = new Color(0f, 0f, 0f, 0.88f);
        }

        TMP_Text[] texts = endPanel.GetComponentsInChildren<TMP_Text>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].color = TextPrimary;
        }
    }

    private void CreateHealthBar(string healthTextName, string key, Color fillColor)
    {
        Transform healthTextTransform = FindInHierarchy(rootCanvas.transform, healthTextName);
        if (healthTextTransform == null) return;

        Transform parent = healthTextTransform.parent;
        if (parent == null) return;

        GameObject barContainer = new GameObject("HealthBar_" + key, typeof(RectTransform), typeof(CanvasRenderer));
        barContainer.transform.SetParent(parent, false);
        barContainer.transform.SetSiblingIndex(healthTextTransform.GetSiblingIndex());

        RectTransform containerRect = barContainer.GetComponent<RectTransform>();
        RectTransform healthTextRect = healthTextTransform.GetComponent<RectTransform>();

        containerRect.anchorMin = healthTextRect.anchorMin;
        containerRect.anchorMax = healthTextRect.anchorMax;
        containerRect.anchoredPosition = healthTextRect.anchoredPosition + new Vector2(0, -25);
        containerRect.sizeDelta = new Vector2(healthTextRect.sizeDelta.x > 10 ? healthTextRect.sizeDelta.x : 140, 14);

        GameObject trackGo = new GameObject("Track", typeof(RectTransform), typeof(Image));
        trackGo.transform.SetParent(barContainer.transform, false);
        RectTransform trackRect = trackGo.GetComponent<RectTransform>();
        trackRect.anchorMin = Vector2.zero;
        trackRect.anchorMax = Vector2.one;
        trackRect.offsetMin = Vector2.zero;
        trackRect.offsetMax = Vector2.zero;
        Image trackImage = trackGo.GetComponent<Image>();
        trackImage.color = HealthBarTrack;
        trackImage.raycastTarget = false;

        GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fillGo.transform.SetParent(barContainer.transform, false);
        RectTransform fillRect = fillGo.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(2, 2);
        fillRect.offsetMax = new Vector2(-2, -2);
        Image fillImage = fillGo.GetComponent<Image>();
        fillImage.color = fillColor;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = 0;
        fillImage.fillAmount = 1f;
        fillImage.raycastTarget = false;

        healthBarFills[key] = fillImage;
    }

    private void ThemeButton(string buttonName, Color accentColor)
    {
        Transform buttonTransform = FindInHierarchy(rootCanvas.transform, buttonName);
        if (buttonTransform == null) return;

        Button button = buttonTransform.GetComponent<Button>();
        Image buttonImage = buttonTransform.GetComponent<Image>();

        if (buttonImage != null)
        {
            buttonImage.color = ButtonNormalColor;
        }

        if (button != null)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = ButtonNormalColor;
            colors.highlightedColor = ButtonHoverColor;
            colors.pressedColor = ButtonPressedColor;
            colors.disabledColor = new Color(ButtonNormalColor.r * 0.4f, ButtonNormalColor.g * 0.4f, ButtonNormalColor.b * 0.4f, 0.5f);
            colors.colorMultiplier = 1f;
            button.colors = colors;
        }

        TMP_Text buttonText = buttonTransform.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.color = accentColor;
        }
    }

    private void ApplyPanelTheme(string panelName, Color color)
    {
        Transform panelTransform = FindInHierarchy(rootCanvas.transform, panelName);
        if (panelTransform == null) return;

        Image panelImage = panelTransform.GetComponent<Image>();
        if (panelImage != null)
        {
            panelImage.color = color;
        }
    }

    private void ColorTextByName(string textName, Color color)
    {
        Transform textTransform = FindInHierarchy(rootCanvas.transform, textName);
        if (textTransform == null) return;

        TMP_Text tmpText = textTransform.GetComponent<TMP_Text>();
        if (tmpText != null)
        {
            tmpText.color = color;
        }
    }

    private static Transform FindInHierarchy(Transform root, string name)
    {
        if (root.name == name) return root;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform result = FindInHierarchy(root.GetChild(i), name);
            if (result != null) return result;
        }

        return null;
    }
}

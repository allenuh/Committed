using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    private static readonly Color BgDark = new Color(0.02f, 0.03f, 0.06f, 1f);
    private static readonly Color PanelColor = new Color(0.03f, 0.04f, 0.08f, 0.85f);
    private static readonly Color AccentCyan = new Color(0.31f, 0.765f, 0.969f, 1f);
    private static readonly Color AccentRed = new Color(1f, 0.33f, 0.33f, 1f);
    private static readonly Color ButtonNormal = new Color(0.08f, 0.1f, 0.2f, 0.95f);
    private static readonly Color ButtonHover = new Color(0.12f, 0.16f, 0.28f, 1f);
    private static readonly Color ButtonPressed = new Color(0.05f, 0.06f, 0.12f, 1f);
    private static readonly Color TextWhite = Color.white;
    private static readonly Color TextGrey = new Color(0.6f, 0.65f, 0.7f, 1f);

    [SerializeField] private string levelSelectSceneName = "Level Select";

    private Canvas rootCanvas;
    private GameObject settingsPanel;

    private void Awake()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = Color.black;
        }

        AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 0.7f);

        MusicManager.EnsureExists();

        EnsureCanvas();
        BuildUI();
    }

    private void EnsureCanvas()
    {
        rootCanvas = FindFirstObjectByType<Canvas>();
        if (rootCanvas != null) return;

        GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        rootCanvas = canvasGo.GetComponent<Canvas>();
        rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esGo = new GameObject("EventSystem",
                typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
        }
    }

    private void BuildUI()
    {
        CreateBackground();
        CreateTitle();
        CreateMenuButtons();
        CreateSettingsPanel();
        CreateVersionText();
    }

    private void CreateBackground()
    {
        Sprite bgSprite = LoadSprite("BattleUI/Background");

        GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bgGo.transform.SetParent(rootCanvas.transform, false);
        StretchFull(bgGo.GetComponent<RectTransform>());

        Image bgImage = bgGo.GetComponent<Image>();
        if (bgSprite != null)
        {
            bgImage.sprite = bgSprite;
            bgImage.type = Image.Type.Simple;
            bgImage.preserveAspect = false;
            bgImage.color = new Color(0.3f, 0.3f, 0.35f, 1f);
        }
        else
        {
            bgImage.color = BgDark;
        }
        bgImage.raycastTarget = false;

        GameObject overlay = new GameObject("DarkOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        overlay.transform.SetParent(rootCanvas.transform, false);
        StretchFull(overlay.GetComponent<RectTransform>());
        Image overlayImg = overlay.GetComponent<Image>();
        overlayImg.color = new Color(0f, 0f, 0.02f, 0.5f);
        overlayImg.raycastTarget = false;
    }

    private void CreateTitle()
    {
        TextMeshProUGUI title = CreateText("TitleText", rootCanvas.transform,
            new Vector2(0, 120), new Vector2(700, 100));
        title.text = "COMMITTED";
        title.fontSize = 72;
        title.fontStyle = FontStyles.Bold;
        title.color = AccentCyan;
        title.alignment = TextAlignmentOptions.Center;

        TextMeshProUGUI subtitle = CreateText("SubtitleText", rootCanvas.transform,
            new Vector2(0, 60), new Vector2(500, 40));
        subtitle.text = "QUEUE-BASED ATTACK CARD BATTLER";
        subtitle.fontSize = 20;
        subtitle.fontStyle = FontStyles.Normal;
        subtitle.color = TextGrey;
        subtitle.alignment = TextAlignmentOptions.Center;
    }

    private void CreateMenuButtons()
    {
        CreateMenuButton("PlayButton", "PLAY", new Vector2(0, -20), new Vector2(280, 55),
            AccentCyan, 28, OnPlayPressed);

        CreateMenuButton("SettingsButton", "SETTINGS", new Vector2(0, -90), new Vector2(280, 55),
            TextWhite, 22, OnSettingsPressed);

        CreateMenuButton("QuitButton", "QUIT", new Vector2(0, -160), new Vector2(280, 55),
            AccentRed, 22, OnQuitPressed);
    }

    private void CreateMenuButton(string name, string label, Vector2 position, Vector2 size,
        Color textColor, float fontSize, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnGo = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnGo.transform.SetParent(rootCanvas.transform, false);

        RectTransform r = btnGo.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = position;
        r.sizeDelta = size;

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
        btn.onClick.AddListener(onClick);

        TextMeshProUGUI btnText = CreateText(name + "Label", btnGo.transform,
            Vector2.zero, Vector2.zero);
        RectTransform tr = btnText.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;
        btnText.text = label;
        btnText.fontSize = fontSize;
        btnText.fontStyle = FontStyles.Bold;
        btnText.color = textColor;
        btnText.alignment = TextAlignmentOptions.Center;
    }

    private void CreateSettingsPanel()
    {
        settingsPanel = new GameObject("SettingsPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        settingsPanel.transform.SetParent(rootCanvas.transform, false);
        StretchFull(settingsPanel.GetComponent<RectTransform>());

        Image panelBg = settingsPanel.GetComponent<Image>();
        panelBg.color = new Color(0f, 0f, 0.02f, 0.92f);

        GameObject box = new GameObject("SettingsBox", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        box.transform.SetParent(settingsPanel.transform, false);

        RectTransform boxR = box.GetComponent<RectTransform>();
        boxR.anchorMin = new Vector2(0.5f, 0.5f);
        boxR.anchorMax = new Vector2(0.5f, 0.5f);
        boxR.anchoredPosition = Vector2.zero;
        boxR.sizeDelta = new Vector2(420, 280);

        Image boxImg = box.GetComponent<Image>();
        boxImg.color = PanelColor;

        TextMeshProUGUI header = CreateText("SettingsHeader", box.transform,
            new Vector2(0, 100), new Vector2(350, 45));
        header.text = "SETTINGS";
        header.fontSize = 32;
        header.fontStyle = FontStyles.Bold;
        header.color = AccentCyan;
        header.alignment = TextAlignmentOptions.Center;

        TextMeshProUGUI volLabel = CreateText("VolumeLabel", box.transform,
            new Vector2(0, 40), new Vector2(350, 30));
        volLabel.text = "MASTER VOLUME";
        volLabel.fontSize = 16;
        volLabel.color = TextGrey;
        volLabel.alignment = TextAlignmentOptions.Center;

        GameObject sliderGo = new GameObject("VolumeSlider", typeof(RectTransform), typeof(Slider));
        sliderGo.transform.SetParent(box.transform, false);

        RectTransform sliderRect = sliderGo.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.anchoredPosition = new Vector2(0, -5);
        sliderRect.sizeDelta = new Vector2(300, 20);

        GameObject trackGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        trackGo.transform.SetParent(sliderGo.transform, false);
        RectTransform trackR = trackGo.GetComponent<RectTransform>();
        trackR.anchorMin = Vector2.zero;
        trackR.anchorMax = Vector2.one;
        trackR.offsetMin = Vector2.zero;
        trackR.offsetMax = Vector2.zero;
        Image trackImg = trackGo.GetComponent<Image>();
        trackImg.color = new Color(0.1f, 0.1f, 0.18f, 1f);

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform fillAreaR = fillArea.GetComponent<RectTransform>();
        fillAreaR.anchorMin = Vector2.zero;
        fillAreaR.anchorMax = Vector2.one;
        fillAreaR.offsetMin = new Vector2(5, 0);
        fillAreaR.offsetMax = new Vector2(-5, 0);

        GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fillGo.transform.SetParent(fillArea.transform, false);
        RectTransform fillR = fillGo.GetComponent<RectTransform>();
        fillR.anchorMin = Vector2.zero;
        fillR.anchorMax = new Vector2(0, 1);
        fillR.offsetMin = Vector2.zero;
        fillR.offsetMax = Vector2.zero;
        fillR.sizeDelta = new Vector2(0, 0);
        Image fillImg = fillGo.GetComponent<Image>();
        fillImg.color = AccentCyan;

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(sliderGo.transform, false);
        RectTransform handleAreaR = handleArea.GetComponent<RectTransform>();
        handleAreaR.anchorMin = Vector2.zero;
        handleAreaR.anchorMax = Vector2.one;
        handleAreaR.offsetMin = new Vector2(10, 0);
        handleAreaR.offsetMax = new Vector2(-10, 0);

        GameObject handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handleGo.transform.SetParent(handleArea.transform, false);
        RectTransform handleR = handleGo.GetComponent<RectTransform>();
        handleR.sizeDelta = new Vector2(20, 0);
        handleR.anchorMin = new Vector2(0, 0);
        handleR.anchorMax = new Vector2(0, 1);
        Image handleImg = handleGo.GetComponent<Image>();
        handleImg.color = TextWhite;

        Slider slider = sliderGo.GetComponent<Slider>();
        slider.fillRect = fillR;
        slider.handleRect = handleR;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = PlayerPrefs.GetFloat("MasterVolume", 0.7f);
        slider.onValueChanged.AddListener(OnVolumeChanged);

        TextMeshProUGUI sfxLabel = CreateText("SFXLabel", box.transform,
            new Vector2(0, -45), new Vector2(350, 30));
        sfxLabel.text = "SFX VOLUME";
        sfxLabel.fontSize = 16;
        sfxLabel.color = TextGrey;
        sfxLabel.alignment = TextAlignmentOptions.Center;

        GameObject sfxSliderGo = new GameObject("SFXSlider", typeof(RectTransform), typeof(Slider));
        sfxSliderGo.transform.SetParent(box.transform, false);

        RectTransform sfxSliderRect = sfxSliderGo.GetComponent<RectTransform>();
        sfxSliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sfxSliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sfxSliderRect.anchoredPosition = new Vector2(0, -70);
        sfxSliderRect.sizeDelta = new Vector2(300, 20);

        GameObject sfxTrackGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        sfxTrackGo.transform.SetParent(sfxSliderGo.transform, false);
        RectTransform sfxTrackR = sfxTrackGo.GetComponent<RectTransform>();
        sfxTrackR.anchorMin = Vector2.zero;
        sfxTrackR.anchorMax = Vector2.one;
        sfxTrackR.offsetMin = Vector2.zero;
        sfxTrackR.offsetMax = Vector2.zero;
        Image sfxTrackImg = sfxTrackGo.GetComponent<Image>();
        sfxTrackImg.color = new Color(0.1f, 0.1f, 0.18f, 1f);

        GameObject sfxFillArea = new GameObject("Fill Area", typeof(RectTransform));
        sfxFillArea.transform.SetParent(sfxSliderGo.transform, false);
        RectTransform sfxFillAreaR = sfxFillArea.GetComponent<RectTransform>();
        sfxFillAreaR.anchorMin = Vector2.zero;
        sfxFillAreaR.anchorMax = Vector2.one;
        sfxFillAreaR.offsetMin = new Vector2(5, 0);
        sfxFillAreaR.offsetMax = new Vector2(-5, 0);

        GameObject sfxFillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        sfxFillGo.transform.SetParent(sfxFillArea.transform, false);
        RectTransform sfxFillR = sfxFillGo.GetComponent<RectTransform>();
        sfxFillR.anchorMin = Vector2.zero;
        sfxFillR.anchorMax = new Vector2(0, 1);
        sfxFillR.offsetMin = Vector2.zero;
        sfxFillR.offsetMax = Vector2.zero;
        sfxFillR.sizeDelta = Vector2.zero;
        Image sfxFillImg = sfxFillGo.GetComponent<Image>();
        sfxFillImg.color = AccentCyan;

        GameObject sfxHandleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        sfxHandleArea.transform.SetParent(sfxSliderGo.transform, false);
        RectTransform sfxHandleAreaR = sfxHandleArea.GetComponent<RectTransform>();
        sfxHandleAreaR.anchorMin = Vector2.zero;
        sfxHandleAreaR.anchorMax = Vector2.one;
        sfxHandleAreaR.offsetMin = new Vector2(10, 0);
        sfxHandleAreaR.offsetMax = new Vector2(-10, 0);

        GameObject sfxHandleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        sfxHandleGo.transform.SetParent(sfxHandleArea.transform, false);
        RectTransform sfxHandleR = sfxHandleGo.GetComponent<RectTransform>();
        sfxHandleR.sizeDelta = new Vector2(20, 0);
        sfxHandleR.anchorMin = new Vector2(0, 0);
        sfxHandleR.anchorMax = new Vector2(0, 1);
        Image sfxHandleImg = sfxHandleGo.GetComponent<Image>();
        sfxHandleImg.color = TextWhite;

        Slider sfxSlider = sfxSliderGo.GetComponent<Slider>();
        sfxSlider.fillRect = sfxFillR;
        sfxSlider.handleRect = sfxHandleR;
        sfxSlider.minValue = 0f;
        sfxSlider.maxValue = 1f;
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.7f);
        sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);

        Button panelCloseBtn = settingsPanel.AddComponent<Button>();
        panelCloseBtn.onClick.AddListener(OnCloseSettings);

        TextMeshProUGUI hint = CreateText("CloseHint", box.transform,
            new Vector2(0, -110), new Vector2(300, 25));
        hint.text = "click anywhere outside to close";
        hint.fontSize = 13;
        hint.color = new Color(0.45f, 0.45f, 0.5f, 0.6f);
        hint.alignment = TextAlignmentOptions.Center;

        settingsPanel.SetActive(false);
    }

    private void CreateVersionText()
    {
        TextMeshProUGUI ver = CreateText("VersionText", rootCanvas.transform,
            new Vector2(0, 0), new Vector2(200, 25));
        RectTransform r = ver.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0f);
        r.anchorMax = new Vector2(0.5f, 0f);
        r.anchoredPosition = new Vector2(0, 20);
        ver.text = "v0.1 - Prototype";
        ver.fontSize = 14;
        ver.color = new Color(0.4f, 0.4f, 0.45f, 0.7f);
        ver.alignment = TextAlignmentOptions.Center;
    }

    private void OnPlayPressed()
    {
        SceneManager.LoadScene(levelSelectSceneName);
    }

    private void OnSettingsPressed()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    private void OnCloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void OnQuitPressed()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("MasterVolume", value);
        PlayerPrefs.Save();
        AudioListener.volume = value;
    }

    private void OnSFXVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();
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

    private static TextMeshProUGUI CreateText(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        go.transform.SetParent(parent, false);

        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = position;
        r.sizeDelta = size;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void StretchFull(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }
}

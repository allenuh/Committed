using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] private LevelSelectMenuController menuController;
    [SerializeField] private int levelIndex;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text labelText;
    [SerializeField] private bool syncLabelFromLevelData = true;

    private void Awake()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }
    }

    private void OnEnable()
    {
        if (button != null)
        {
            button.onClick.AddListener(OnPressed);
        }

        RefreshButton();
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnPressed);
        }
    }

    public int LevelIndex => levelIndex;

    public bool IsCompleted
    {
        get { return menuController != null && menuController.IsLevelCompleted(levelIndex); }
    }

    public bool IsUnlocked
    {
        get { return menuController != null && menuController.IsLevelUnlocked(levelIndex); }
    }

    [ContextMenu("Refresh Button")]
    public void RefreshButton()
    {
        if (menuController == null)
        {
            return;
        }

        bool validIndex = menuController.IsValidLevelIndex(levelIndex);
        bool unlocked = menuController.IsLevelUnlocked(levelIndex);

        if (button != null)
        {
            button.interactable = validIndex && unlocked;
        }

        if (syncLabelFromLevelData && labelText != null)
        {
            string displayName = menuController.GetLevelDisplayName(levelIndex);
            if (validIndex && !unlocked)
            {
                labelText.text = displayName + " (Locked)";
            }
            else if (menuController.IsLevelCompleted(levelIndex))
            {
                labelText.text = displayName + " (Complete)";
            }
            else
            {
                labelText.text = displayName;
            }
        }
    }

    public void SetLevelIndex(int index)
    {
        levelIndex = index;
        RefreshButton();
    }

    private void OnPressed()
    {
        if (menuController == null)
        {
            return;
        }

        menuController.LoadLevelByIndex(levelIndex);
    }
}

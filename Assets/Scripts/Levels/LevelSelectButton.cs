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

    [ContextMenu("Refresh Button")]
    public void RefreshButton()
    {
        if (menuController == null)
        {
            return;
        }

        bool validIndex = menuController.IsValidLevelIndex(levelIndex);
        if (button != null)
        {
            button.interactable = validIndex;
        }

        if (syncLabelFromLevelData && labelText != null)
        {
            labelText.text = menuController.GetLevelDisplayName(levelIndex);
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

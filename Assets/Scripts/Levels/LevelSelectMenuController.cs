using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectMenuController : MonoBehaviour
{
    [Header("Level Data")]
    [SerializeField] private LevelData[] levels;

    [Header("Scene")]
    [SerializeField] private string battleSceneName = "Battle";

    private void Awake()
    {
        if (levels == null)
        {
            levels = new LevelData[0];
        }

        if (FindFirstObjectByType<LevelSelectUITheme>() == null)
        {
            gameObject.AddComponent<LevelSelectUITheme>();
        }
    }

    public int GetLevelCount()
    {
        return levels != null ? levels.Length : 0;
    }

    public bool IsValidLevelIndex(int levelIndex)
    {
        return levelIndex >= 0 && levelIndex < GetLevelCount();
    }

    public bool IsLevelUnlocked(int levelIndex)
    {
        return LevelProgressManager.IsLevelUnlocked(levelIndex);
    }

    public bool IsLevelCompleted(int levelIndex)
    {
        return LevelProgressManager.IsLevelCompleted(levelIndex);
    }

    public string GetLevelDisplayName(int levelIndex)
    {
        if (!IsValidLevelIndex(levelIndex))
        {
            return $"Level {levelIndex + 1}";
        }

        LevelData level = levels[levelIndex];
        if (level == null || string.IsNullOrWhiteSpace(level.displayName))
        {
            return $"Level {levelIndex + 1}";
        }

        return level.displayName;
    }

    public void LoadLevelByIndex(int levelIndex)
    {
        if (!IsValidLevelIndex(levelIndex))
        {
            return;
        }

        LevelSessionState.SetSelectedLevel(levels[levelIndex], levelIndex);
        SceneManager.LoadScene(battleSceneName);
    }

    // Optional fallback for any existing button wiring.
    public void OnPlayPressed()
    {
        LoadLevelByIndex(0);
    }
}

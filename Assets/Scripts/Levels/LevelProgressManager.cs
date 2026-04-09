using UnityEngine;

public static class LevelProgressManager
{
    private const string CompletedKeyPrefix = "LevelCompleted_";
    private const string HighestUnlockedKey = "HighestUnlockedLevel";

    public static int HighestUnlockedLevel
    {
        get { return PlayerPrefs.GetInt(HighestUnlockedKey, 0); }
        private set
        {
            PlayerPrefs.SetInt(HighestUnlockedKey, value);
            PlayerPrefs.Save();
        }
    }

    public static bool IsLevelUnlocked(int levelIndex)
    {
        return levelIndex <= HighestUnlockedLevel;
    }

    public static bool IsLevelCompleted(int levelIndex)
    {
        return PlayerPrefs.GetInt(CompletedKeyPrefix + levelIndex, 0) == 1;
    }

    public static void MarkLevelCompleted(int levelIndex)
    {
        PlayerPrefs.SetInt(CompletedKeyPrefix + levelIndex, 1);

        if (levelIndex + 1 > HighestUnlockedLevel)
        {
            HighestUnlockedLevel = levelIndex + 1;
        }

        PlayerPrefs.Save();
    }

    public static void ResetAllProgress()
    {
        for (int i = 0; i < 50; i++)
        {
            PlayerPrefs.DeleteKey(CompletedKeyPrefix + i);
        }

        PlayerPrefs.DeleteKey(HighestUnlockedKey);
        PlayerPrefs.Save();
    }
}

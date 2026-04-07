using System;
using UnityEngine;

[Serializable]
public class EnemyLevelData
{
    public EnemyPrototypeId prototypeId = EnemyPrototypeId.None;
    public string unitName = "Enemy";
    public int maxHealth = 20;
    public int attackDamage = 5;

    public EnemyLevelData Clone()
    {
        return new EnemyLevelData
        {
            prototypeId = prototypeId,
            unitName = unitName,
            maxHealth = maxHealth,
            attackDamage = attackDamage
        };
    }
}

[Serializable]
public class LevelData
{
    public string levelId = "level_01";
    public string displayName = "Level 1";
    [TextArea] public string description;
    [Range(1, 3)] public int enemyCount = 2;
    public EnemyLevelData enemy1 = new EnemyLevelData { unitName = "Enemy1", maxHealth = 20, attackDamage = 5 };
    public EnemyLevelData enemy2 = new EnemyLevelData { unitName = "Enemy2", maxHealth = 20, attackDamage = 5 };
    public EnemyLevelData enemy3 = new EnemyLevelData { unitName = "Enemy3", maxHealth = 20, attackDamage = 5 };

    public int GetClampedEnemyCount(int maxCount = 3)
    {
        return Mathf.Clamp(enemyCount, 1, Mathf.Max(1, maxCount));
    }

    public EnemyLevelData GetEnemyData(int index)
    {
        switch (index)
        {
            case 0:
                return enemy1;
            case 1:
                return enemy2;
            case 2:
                return enemy3;
            default:
                return null;
        }
    }

    public LevelData Clone()
    {
        return new LevelData
        {
            levelId = levelId,
            displayName = displayName,
            description = description,
            enemyCount = enemyCount,
            enemy1 = enemy1 != null ? enemy1.Clone() : null,
            enemy2 = enemy2 != null ? enemy2.Clone() : null,
            enemy3 = enemy3 != null ? enemy3.Clone() : null
        };
    }
}

public static class LevelSessionState
{
    public static LevelData SelectedLevel { get; private set; }
    public static int SelectedLevelIndex { get; private set; } = -1;

    public static void SetSelectedLevel(LevelData level, int levelIndex)
    {
        SelectedLevel = level != null ? level.Clone() : null;
        SelectedLevelIndex = levelIndex;
    }

    public static void Clear()
    {
        SelectedLevel = null;
        SelectedLevelIndex = -1;
    }
}

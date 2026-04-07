using TMPro;
using UnityEngine;

public class EnemyAIPrototype : MonoBehaviour
{
    private const int PreviewTurns = 15;

    [SerializeField] private TMP_Text moveOutputText;

    private int currentTurn = 1;

    public static EnemyPrototypeDefinition GetDefinition()
    {
        return new EnemyPrototypeDefinition
        {
            // unitName = "Enemy 1",
            unitName = "Attack Bot",
            maxHealth = 20,
            attackDamage = 5
        };
    }

    public static ActionType GetActionTypeForTurn(int turn, ref int stateValue)
    {
        int patternIndex = (turn - 1) % 3;
        switch (patternIndex)
        {
            case 0:
                return ActionType.Wait;
            case 1:
                return ActionType.Attack;
            default:
                return ActionType.Block;
        }
    }

    private void Start()
    {
        LogInitialPreviewToConsole();
    }

    public void OutputNextMove()
    {
        int unusedState = 0;
        ActionType action = GetActionTypeForTurn(currentTurn, ref unusedState);
        string nextMoveText = $"Turn {currentTurn}: {EnemyPrototypeCatalog.ToPreviewLabel(action)}";

        if (moveOutputText != null)
        {
            moveOutputText.text = nextMoveText;
        }
        else
        {
            Debug.LogWarning("EnemyAIPrototype: No TMP text field assigned.");
        }

        currentTurn++;
    }

    public void ResetTurnCounter()
    {
        currentTurn = 1;

        if (moveOutputText != null)
        {
            moveOutputText.text = "Turn 1: [move]";
        }
    }

    private void LogInitialPreviewToConsole()
    {
        int unusedState = 0;
        for (int turn = 1; turn <= PreviewTurns; turn++)
        {
            ActionType action = GetActionTypeForTurn(turn, ref unusedState);
            Debug.Log($"Turn {turn}: {EnemyPrototypeCatalog.ToPreviewLabel(action)}");
        }
    }
}

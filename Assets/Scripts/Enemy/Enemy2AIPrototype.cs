using TMPro;
using UnityEngine;

public class Enemy2AIPrototype : MonoBehaviour
{
    private const int PreviewTurns = 15;

    [SerializeField] private TMP_Text moveOutputText;

    private int currentTurn = 1;

    public static EnemyPrototypeDefinition GetDefinition()
    {
        return new EnemyPrototypeDefinition
        {
            // unitName = "Enemy 2",
            unitName = "Attack Drone",
            maxHealth = 22,
            attackDamage = 4
        };
    }

    public static ActionType GetActionTypeForTurn(int turn, ref int stateValue)
    {
        int remainder = turn % 3;
        float roll = Random.value;

        switch (remainder)
        {
            case 1:
                return roll < 0.7f ? ActionType.Attack : ActionType.Block;
            case 2:
                if (roll < 0.45f)
                {
                    return ActionType.Counter;
                }

                if (roll < 0.9f)
                {
                    return ActionType.Block;
                }

                return ActionType.HeavyAttack;
            default:
                return ActionType.Wait;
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
            Debug.LogWarning("Enemy2AIPrototype: No TMP text field assigned.");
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
        Random.State savedRandomState = Random.state;
        int unusedState = 0;

        for (int turn = 1; turn <= PreviewTurns; turn++)
        {
            ActionType action = GetActionTypeForTurn(turn, ref unusedState);
            Debug.Log($"Turn {turn}: {EnemyPrototypeCatalog.ToPreviewLabel(action)}");
        }

        Random.state = savedRandomState;
    }
}

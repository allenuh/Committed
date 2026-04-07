using TMPro;
using UnityEngine;

public class Enemy3AIPrototype : MonoBehaviour
{
    private const int PreviewTurns = 15;

    [SerializeField] private TMP_Text moveOutputText;

    private int currentTurn = 1;

    public static EnemyPrototypeDefinition GetDefinition()
    {
        return new EnemyPrototypeDefinition
        {
            // unitName = "Enemy 3",
            unitName = "Heavy Attack Droid",
            maxHealth = 15,
            attackDamage = 7
        };
    }

    public static ActionType GetActionTypeForTurn(int turn, ref int stateValue)
    {
        if (turn == 1)
        {
            return ActionType.HeavyAttack;
        }

        float roll = Random.value;
        if (roll < 0.4f)
        {
            return ActionType.Block;
        }

        if (roll < 0.6f)
        {
            return ActionType.Counter;
        }

        return ActionType.Wait;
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
            Debug.LogWarning("Enemy3AIPrototype: No TMP text field assigned.");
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

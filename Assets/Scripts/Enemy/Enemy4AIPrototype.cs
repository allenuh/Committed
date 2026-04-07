using TMPro;
using UnityEngine;

public class Enemy4AIPrototype : MonoBehaviour
{
    private const int PreviewTurns = 15;

    [SerializeField] private TMP_Text moveOutputText;

    private int currentTurn = 1;
    private int bulkUpsQueued;

    public static EnemyPrototypeDefinition GetDefinition()
    {
        return new EnemyPrototypeDefinition
        {
            // unitName = "Enemy 4",
            unitName = "Buff Bot",
            maxHealth = 28,
            attackDamage = 7
        };
    }

    public static ActionType GetActionTypeForTurn(int turn, ref int stateValue)
    {
        if (stateValue >= 3)
        {
            return ActionType.Attack;
        }

        int remainder = turn % 3;
        if (remainder == 1)
        {
            stateValue++;
            return ActionType.Block;
        }

        float roll = Random.value;
        if (roll < 0.3f)
        {
            return ActionType.Attack;
        }

        if (roll < 0.7f)
        {
            return ActionType.Block;
        }

        return ActionType.Wait;
    }

    private void Start()
    {
        LogInitialPreviewToConsole();
    }

    public void OutputNextMove()
    {
        ActionType action = GetActionTypeForTurn(currentTurn, ref bulkUpsQueued);
        string nextMoveText = $"Turn {currentTurn}: {EnemyPrototypeCatalog.ToPreviewLabel(action)}";

        if (moveOutputText != null)
        {
            moveOutputText.text = nextMoveText;
        }
        else
        {
            Debug.LogWarning("Enemy4AIPrototype: No TMP text field assigned.");
        }

        currentTurn++;
    }

    public void ResetTurnCounter()
    {
        currentTurn = 1;
        bulkUpsQueued = 0;

        if (moveOutputText != null)
        {
            moveOutputText.text = "Turn 1: [move]";
        }
    }

    private void LogInitialPreviewToConsole()
    {
        Random.State savedRandomState = Random.state;
        int savedState = bulkUpsQueued;

        for (int turn = 1; turn <= PreviewTurns; turn++)
        {
            ActionType action = GetActionTypeForTurn(turn, ref bulkUpsQueued);
            Debug.Log($"Turn {turn}: {EnemyPrototypeCatalog.ToPreviewLabel(action)}");
        }

        Random.state = savedRandomState;
        bulkUpsQueued = savedState;
    }
}

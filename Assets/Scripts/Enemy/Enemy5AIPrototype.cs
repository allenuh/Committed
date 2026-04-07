using TMPro;
using UnityEngine;

public class Enemy5AIPrototype : MonoBehaviour
{
    private const int PreviewTurns = 15;

    [SerializeField] private TMP_Text moveOutputText;

    private int currentTurn = 1;

    public static EnemyPrototypeDefinition GetDefinition()
    {
        return new EnemyPrototypeDefinition
        {
            // unitName = "Enemy 5",
            unitName = "Nuke Droid",
            maxHealth = 15,
            attackDamage = 1
        };
    }

    public static ActionType GetActionTypeForTurn(int turn, ref int stateValue)
    {
        if (turn <= 1)
        {
            return ActionType.Attack;
        }

        int patternIndex = (turn - 2) % 2;
        return patternIndex == 0 ? ActionType.Block : ActionType.Wait;
    }

    private void Start()
    {
        LogInitialPreviewToConsole();
    }

    public void OutputNextMove()
    {
        int unusedState = 0;
        ActionType action = GetActionTypeForTurn(currentTurn, ref unusedState);
        string label = currentTurn == 1 ? "Queue Nuke Attack" : EnemyPrototypeCatalog.ToPreviewLabel(action);
        string nextMoveText = $"Turn {currentTurn}: {label}";

        if (moveOutputText != null)
        {
            moveOutputText.text = nextMoveText;
        }
        else
        {
            Debug.LogWarning("Enemy5AIPrototype: No TMP text field assigned.");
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
            string label = turn == 1 ? "Queue Nuke Attack" : EnemyPrototypeCatalog.ToPreviewLabel(action);
            Debug.Log($"Turn {turn}: {label}");
        }
    }
}

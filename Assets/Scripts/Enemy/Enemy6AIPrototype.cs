using TMPro;
using UnityEngine;

public class Enemy6AIPrototype : MonoBehaviour
{
    private const int PreviewTurns = 15;

    [SerializeField] private TMP_Text moveOutputText;

    private int currentTurn = 1;

    public static EnemyPrototypeDefinition GetDefinition()
    {
        return new EnemyPrototypeDefinition
        {
            // unitName = "Enemy 6",
            unitName = "Timeline Terminator",
            maxHealth = 20,
            attackDamage = 6
        };
    }

    public static ActionType GetActionTypeForTurn(int turn, ref int stateValue)
    {
        int patternIndex = (turn - 1) % 3;
        return patternIndex == 0 ? ActionType.Attack : ActionType.Wait;
    }

    private void Start()
    {
        LogInitialPreviewToConsole();
    }

    public void OutputNextMove()
    {
        int unusedState = 0;
        ActionType action = GetActionTypeForTurn(currentTurn, ref unusedState);
        string nextMoveText = $"Turn {currentTurn}: {GetPreviewLabel(action)}";

        if (moveOutputText != null)
        {
            moveOutputText.text = nextMoveText;
        }
        else
        {
            Debug.LogWarning("Enemy6AIPrototype: No TMP text field assigned.");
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
            Debug.Log($"Turn {turn}: {GetPreviewLabel(action)}");
        }
    }

    private static string GetPreviewLabel(ActionType actionType)
    {
        if (actionType == ActionType.Attack)
        {
            return "Queue Timeline Slash";
        }

        return EnemyPrototypeCatalog.ToPreviewLabel(actionType);
    }
}

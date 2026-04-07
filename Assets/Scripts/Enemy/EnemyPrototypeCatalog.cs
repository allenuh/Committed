using UnityEngine;

public enum EnemyPrototypeId
{
    None,
    Enemy1,
    Enemy2,
    Enemy3,
    Enemy4,
    Enemy5,
    Enemy6
}

public struct EnemyPrototypeDefinition
{
    public string unitName;
    public int maxHealth;
    public int attackDamage;
}

public static class EnemyPrototypeCatalog
{
    public static EnemyPrototypeDefinition GetDefinition(EnemyPrototypeId prototypeId)
    {
        switch (prototypeId)
        {
            case EnemyPrototypeId.Enemy1:
                return EnemyAIPrototype.GetDefinition();
            case EnemyPrototypeId.Enemy2:
                return Enemy2AIPrototype.GetDefinition();
            case EnemyPrototypeId.Enemy3:
                return Enemy3AIPrototype.GetDefinition();
            case EnemyPrototypeId.Enemy4:
                return Enemy4AIPrototype.GetDefinition();
            case EnemyPrototypeId.Enemy5:
                return Enemy5AIPrototype.GetDefinition();
            case EnemyPrototypeId.Enemy6:
                return Enemy6AIPrototype.GetDefinition();
            default:
                return new EnemyPrototypeDefinition
                {
                    unitName = "Enemy",
                    maxHealth = 20,
                    attackDamage = 5
                };
        }
    }

    public static ActionType GetActionTypeForTurn(EnemyPrototypeId prototypeId, int turn, ref int stateValue)
    {
        switch (prototypeId)
        {
            case EnemyPrototypeId.Enemy1:
                return EnemyAIPrototype.GetActionTypeForTurn(turn, ref stateValue);
            case EnemyPrototypeId.Enemy2:
                return Enemy2AIPrototype.GetActionTypeForTurn(turn, ref stateValue);
            case EnemyPrototypeId.Enemy3:
                return Enemy3AIPrototype.GetActionTypeForTurn(turn, ref stateValue);
            case EnemyPrototypeId.Enemy4:
                return Enemy4AIPrototype.GetActionTypeForTurn(turn, ref stateValue);
            case EnemyPrototypeId.Enemy5:
                return Enemy5AIPrototype.GetActionTypeForTurn(turn, ref stateValue);
            case EnemyPrototypeId.Enemy6:
                return Enemy6AIPrototype.GetActionTypeForTurn(turn, ref stateValue);
            default:
                return ActionType.Attack;
        }
    }

    public static string ToPreviewLabel(ActionType actionType)
    {
        switch (actionType)
        {
            case ActionType.Attack:
                return "Queue Attack";
            case ActionType.HeavyAttack:
                return "Queue Heavy Attack";
            case ActionType.Block:
                return "Queue Block";
            case ActionType.Counter:
                return "Queue Counter";
            default:
                return "Wait";
        }
    }
}

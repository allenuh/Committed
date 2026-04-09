using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum ActionType
{
    Attack,
    HeavyAttack,
    Block,
    Counter,
    Wait
}

public struct QueuedAction
{
    public int resolveTurn;
    public int sequence;
    public BattleActor caster;
    public BattleActor target;
    public ActionType type;
    public int amount;
    public string customActionName;
}

public class TimelineBattleController : MonoBehaviour
{
    private const int AttackDelay = 2;
    private const int HeavyAttackDelay = 3;
    private const int BlockDelay = 1;
    private const int CounterDelay = 2;
    private const int NukeDelay = 8;
    private const int NukeDamage = 999;

    private const int HeavyAttackDamageMultiplier = 2;
    private const int TimelineSlashBonusPerQueuedAction = 2;
    private const int TimelineSlashMaxBonusDamage = 10;

    private const int PlayerStartingMana = 3;
    private const int PlayerManaRegenPerTurn = 2;
    private const int AttackManaCost = 2;
    private const int HeavyAttackManaCost = 3;
    private const int BlockManaCost = 1;
    private const int CounterManaCost = 2;

    private const int DefaultEnemyHealth = 20;
    private const int DefaultEnemyAttackDamage = 5;
    private const int MaxEnemyCount = 3;

    [Header("Scene References")]
    [SerializeField] private BattleActor playerActor;
    [SerializeField] private BattleActor enemy1Actor;
    [SerializeField] private BattleActor enemy2Actor;
    [SerializeField] private BattleActor enemy3Actor;
    [SerializeField] private TimelineBattleView view;
    [SerializeField] private string levelSelectSceneName = "Level Select";

    private readonly List<QueuedAction> queuedActions = new List<QueuedAction>();
    private readonly List<string> timelineLogLines = new List<string>();

    private BattleActor[] enemyActors;
    private bool[] enemyUsesAttackPattern;
    private EnemyPrototypeId[] enemyPrototypeIds;
    private int[] enemyBehaviorTurns;
    private int[] enemyBehaviorStates;

    private int currentTurn;
    private int nextSequence;
    private int playerMana;

    private bool battleEnded;
    private bool waitingForPlayerAction;
    private bool playerTurnLockedByWait;
    private bool hasEnteredPlayerTurn;

    private ActionType? selectedPlayerAction;

    private bool allowAttack = true;
    private bool allowHeavyAttack = true;
    private bool allowBlock = true;
    private bool allowCounter = true;
    private bool allowWait = true;

    private void Awake()
    {
        EnsureUIThemeExists();

        enemyActors = new[] { enemy1Actor, enemy2Actor, enemy3Actor };
        enemyUsesAttackPattern = new bool[enemyActors.Length];
        enemyPrototypeIds = new EnemyPrototypeId[enemyActors.Length];
        enemyBehaviorTurns = new int[enemyActors.Length];
        enemyBehaviorStates = new int[enemyActors.Length];

        view.BindButtons(
            OnSelectAttackCardPressed,
            OnSelectHeavyAttackCardPressed,
            OnSelectBlockCardPressed,
            OnSelectCounterCardPressed,
            OnSelectWaitCardPressed,
            OnTargetEnemy1Pressed,
            OnTargetEnemy2Pressed,
            OnTargetEnemy3Pressed,
            OnTargetPlayerPressed,
            OnNextTurnPressed);
        view.BindEndBattleButtons(OnBackToLevelSelectPressed);
    }

    private void Start()
    {
        StartBattle();
    }

    private void OnDestroy()
    {
        view.UnbindButtons(
            OnSelectAttackCardPressed,
            OnSelectHeavyAttackCardPressed,
            OnSelectBlockCardPressed,
            OnSelectCounterCardPressed,
            OnSelectWaitCardPressed,
            OnTargetEnemy1Pressed,
            OnTargetEnemy2Pressed,
            OnTargetEnemy3Pressed,
            OnTargetPlayerPressed,
            OnNextTurnPressed);
        view.UnbindEndBattleButtons(OnBackToLevelSelectPressed);
    }

    public void OnSelectAttackCardPressed()
    {
        SelectPlayerAction(ActionType.Attack);
    }

    public void OnSelectHeavyAttackCardPressed()
    {
        SelectPlayerAction(ActionType.HeavyAttack);
    }

    public void OnSelectBlockCardPressed()
    {
        SelectPlayerAction(ActionType.Block);
    }

    public void OnSelectCounterCardPressed()
    {
        SelectPlayerAction(ActionType.Counter);
    }

    public void OnSelectWaitCardPressed()
    {
        SelectPlayerAction(ActionType.Wait);
    }

    public void OnTargetEnemy1Pressed()
    {
        TryQueueSelectedPlayerAction(GetEnemy(0));
    }

    public void OnTargetEnemy2Pressed()
    {
        TryQueueSelectedPlayerAction(GetEnemy(1));
    }

    public void OnTargetEnemy3Pressed()
    {
        TryQueueSelectedPlayerAction(GetEnemy(2));
    }

    public void OnTargetPlayerPressed()
    {
        TryQueueSelectedPlayerAction(playerActor);
    }

    public void OnNextTurnPressed()
    {
        if (battleEnded || !waitingForPlayerAction)
        {
            return;
        }

        waitingForPlayerAction = false;
        playerTurnLockedByWait = false;
        selectedPlayerAction = null;
        view.SetCardHighlight(null);
        view.SetCardButtonsEnabled(false, false, false, false, false);
        view.SetTargetButtonsEnabled(false, false, false, false);
        view.SetNextTurnEnabled(false);

        currentTurn++;
        BeginTurn();
    }

    public void OnBackToLevelSelectPressed()
    {
        if (string.IsNullOrWhiteSpace(levelSelectSceneName))
        {
            return;
        }

        SceneManager.LoadScene(levelSelectSceneName);
    }

    private void StartBattle()
    {
        queuedActions.Clear();
        timelineLogLines.Clear();

        nextSequence = 0;
        currentTurn = 1;
        playerMana = PlayerStartingMana;

        battleEnded = false;
        waitingForPlayerAction = false;
        playerTurnLockedByWait = false;
        hasEnteredPlayerTurn = false;
        selectedPlayerAction = null;

        for (int i = 0; i < enemyUsesAttackPattern.Length; i++)
        {
            enemyUsesAttackPattern[i] = true;
            enemyPrototypeIds[i] = EnemyPrototypeId.None;
            enemyBehaviorTurns[i] = 0;
            enemyBehaviorStates[i] = 0;
        }

        ConfigurePlayerActionUnlocks();
        ApplySelectedLevelData();

        playerActor.ResetState();
        for (int i = 0; i < enemyActors.Length; i++)
        {
            if (IsActiveEnemy(enemyActors[i]))
            {
                enemyActors[i].ResetState();
            }
        }

        view.SetNextTurnEnabled(false);
        view.SetCardButtonsEnabled(false, false, false, false, false);
        view.SetTargetButtonsEnabled(false, false, false, false);
        view.SetEndBattlePanelVisible(false);
        view.SetMana(playerMana);

        LogTimeline("Battle started.");
        BeginTurn();
    }

    private void ConfigurePlayerActionUnlocks()
    {
        allowAttack = true;
        allowWait = true;
        allowBlock = false;
        allowHeavyAttack = false;
        allowCounter = false;

        int levelIndex = LevelSessionState.SelectedLevelIndex;
        if (levelIndex < 0)
        {
            allowBlock = true;
            allowHeavyAttack = true;
            allowCounter = true;
            return;
        }

        if (levelIndex >= 1)
        {
            allowBlock = true;
        }

        if (levelIndex >= 2)
        {
            allowHeavyAttack = true;
        }

        if (levelIndex >= 3)
        {
            allowCounter = true;
        }
    }

    private void ApplySelectedLevelData()
    {
        LevelData selectedLevel = LevelSessionState.SelectedLevel;
        if (selectedLevel == null)
        {
            SetEnemySlotActive(GetEnemy(0), true);
            SetEnemySlotActive(GetEnemy(1), true);
            SetEnemySlotActive(GetEnemy(2), false);
            return;
        }

        int enemyCount = selectedLevel.GetClampedEnemyCount(MaxEnemyCount);
        for (int i = 0; i < enemyActors.Length; i++)
        {
            bool isActive = i < enemyCount;
            SetEnemySlotActive(enemyActors[i], isActive);
            ApplyEnemyData(i, enemyActors[i], selectedLevel.GetEnemyData(i), i + 1);
        }

        if (!string.IsNullOrWhiteSpace(selectedLevel.displayName))
        {
            LogTimeline($"Loaded {selectedLevel.displayName}.");
        }
    }

    private void ApplyEnemyData(int enemyIndex, BattleActor actor, EnemyLevelData enemyData, int fallbackNumber)
    {
        if (actor == null || !actor.gameObject.activeSelf)
        {
            return;
        }

        enemyPrototypeIds[enemyIndex] = enemyData != null ? enemyData.prototypeId : EnemyPrototypeId.None;

        if (enemyPrototypeIds[enemyIndex] != EnemyPrototypeId.None)
        {
            EnemyPrototypeDefinition definition = EnemyPrototypeCatalog.GetDefinition(enemyPrototypeIds[enemyIndex]);
            actor.Configure(definition.unitName, UnitSide.Enemy, definition.maxHealth, definition.attackDamage);
            return;
        }

        string enemyName = $"Enemy{fallbackNumber}";
        int enemyHealth = DefaultEnemyHealth;
        int enemyAttack = DefaultEnemyAttackDamage;

        if (enemyData != null)
        {
            if (!string.IsNullOrWhiteSpace(enemyData.unitName))
            {
                enemyName = enemyData.unitName;
            }

            enemyHealth = enemyData.maxHealth;
            enemyAttack = enemyData.attackDamage;
        }

        actor.Configure(enemyName, UnitSide.Enemy, enemyHealth, enemyAttack);
    }

    private void SetEnemySlotActive(BattleActor actor, bool isActive)
    {
        if (actor == null)
        {
            return;
        }

        actor.gameObject.SetActive(isActive);
    }

    private void BeginTurn()
    {
        ResolveDueActionsForCurrentTurn();
        if (EvaluateBattleState())
        {
            return;
        }

        QueueEnemyActionsForTurn();
        if (!playerActor.IsAlive)
        {
            EndBattle("Defeat.", false);
            return;
        }

        if (hasEnteredPlayerTurn)
        {
            playerMana += PlayerManaRegenPerTurn;
        }
        else
        {
            hasEnteredPlayerTurn = true;
        }

        waitingForPlayerAction = true;
        playerTurnLockedByWait = false;
        selectedPlayerAction = null;

        view.SetNextTurnEnabled(true);
        RefreshPlayerInputUi();
        UpdateView();
    }

    private void QueueEnemyActionsForTurn()
    {
        for (int i = 0; i < enemyActors.Length; i++)
        {
            QueueEnemyAction(i);
        }
    }

    private void QueueEnemyAction(int enemyIndex)
    {
        BattleActor enemy = GetEnemy(enemyIndex);
        if (!IsActiveEnemy(enemy))
        {
            return;
        }

        if (!enemy.IsAlive)
        {
            LogTimeline($"Turn {currentTurn}: {enemy.UnitName} is defeated and skips.");
            return;
        }

        ActionType actionType = GetEnemyActionForTurn(enemyIndex);
        QueueEnemyActionByType(enemyIndex, enemy, actionType);
    }

    private ActionType GetEnemyActionForTurn(int enemyIndex)
    {
        EnemyPrototypeId prototypeId = enemyPrototypeIds[enemyIndex];
        if (prototypeId == EnemyPrototypeId.None)
        {
            bool shouldAttack = enemyUsesAttackPattern[enemyIndex];
            enemyUsesAttackPattern[enemyIndex] = !enemyUsesAttackPattern[enemyIndex];
            return shouldAttack ? ActionType.Attack : ActionType.Block;
        }

        enemyBehaviorTurns[enemyIndex]++;
        int behaviorState = enemyBehaviorStates[enemyIndex];
        ActionType actionType = EnemyPrototypeCatalog.GetActionTypeForTurn(prototypeId, enemyBehaviorTurns[enemyIndex], ref behaviorState);
        enemyBehaviorStates[enemyIndex] = behaviorState;
        return actionType;
    }

    private void QueueEnemyActionByType(int enemyIndex, BattleActor enemy, ActionType actionType)
    {
        if (actionType == ActionType.Wait)
        {
            LogTimeline($"Turn {currentTurn}: {enemy.UnitName} waited.");
            return;
        }

        if (actionType == ActionType.Block || actionType == ActionType.Counter)
        {
            int delay = GetEnemyActionDelay(enemyIndex, actionType);
            QueueAction(enemy, enemy, actionType, 0, delay);
            LogTimeline($"Turn {currentTurn}: {enemy.UnitName} queued {actionType} for turn {currentTurn + delay}.");
            return;
        }

        bool isNukeAttack = IsEnemyFiveNukeAttack(enemyIndex, actionType);
        bool isTimelineSlash = IsEnemySixTimelineSlash(enemyIndex, actionType);
        int attackAmount = GetEnemyAttackAmount(enemyIndex, enemy, actionType);
        int attackDelay = GetEnemyActionDelay(enemyIndex, actionType);
        string customActionName = isTimelineSlash ? "Timeline Slash" : null;
        QueueAction(enemy, playerActor, actionType, attackAmount, attackDelay, customActionName);

        if (isNukeAttack)
        {
            LogTimeline($"Turn {currentTurn}: {enemy.UnitName} queued Nuke Attack for turn {currentTurn + attackDelay}.");
            return;
        }

        if (isTimelineSlash)
        {
            LogTimeline(
                $"Turn {currentTurn}: {enemy.UnitName} queued Timeline Slash ({attackAmount} damage) for turn {currentTurn + attackDelay}.");
            return;
        }

        LogTimeline($"Turn {currentTurn}: {enemy.UnitName} queued {actionType} for turn {currentTurn + attackDelay}.");
    }

    private int GetEnemyAttackAmount(int enemyIndex, BattleActor enemy, ActionType actionType)
    {
        if (IsEnemyFiveNukeAttack(enemyIndex, actionType))
        {
            return NukeDamage;
        }

        if (actionType == ActionType.HeavyAttack)
        {
            return Mathf.Max(1, enemy.AttackDamage * HeavyAttackDamageMultiplier);
        }

        if (IsEnemySixTimelineSlash(enemyIndex, actionType))
        {
            int bonusDamage = Mathf.Min(
                queuedActions.Count * TimelineSlashBonusPerQueuedAction,
                TimelineSlashMaxBonusDamage);
            return Mathf.Max(1, enemy.AttackDamage + bonusDamage);
        }

        return enemy.AttackDamage;
    }

    private int GetEnemyActionDelay(int enemyIndex, ActionType actionType)
    {
        if (IsEnemyFiveNukeAttack(enemyIndex, actionType))
        {
            return NukeDelay;
        }

        return GetDefaultDelayForAction(actionType);
    }

    private int GetDefaultDelayForAction(ActionType actionType)
    {
        switch (actionType)
        {
            case ActionType.Attack:
                return AttackDelay;
            case ActionType.HeavyAttack:
                return HeavyAttackDelay;
            case ActionType.Block:
                return BlockDelay;
            case ActionType.Counter:
                return CounterDelay;
            default:
                return 0;
        }
    }

    private bool IsEnemyFiveNukeAttack(int enemyIndex, ActionType actionType)
    {
        return enemyPrototypeIds[enemyIndex] == EnemyPrototypeId.Enemy5 &&
               enemyBehaviorTurns[enemyIndex] == 1 &&
               actionType == ActionType.Attack;
    }

    private bool IsEnemySixTimelineSlash(int enemyIndex, ActionType actionType)
    {
        return enemyPrototypeIds[enemyIndex] == EnemyPrototypeId.Enemy6 && actionType == ActionType.Attack;
    }

    private void ResolveDueActionsForCurrentTurn()
    {
        List<QueuedAction> dueActions = new List<QueuedAction>();

        for (int i = 0; i < queuedActions.Count; i++)
        {
            if (queuedActions[i].resolveTurn <= currentTurn)
            {
                dueActions.Add(queuedActions[i]);
            }
        }

        dueActions.Sort((left, right) =>
        {
            int turnCompare = left.resolveTurn.CompareTo(right.resolveTurn);
            return turnCompare != 0 ? turnCompare : left.sequence.CompareTo(right.sequence);
        });

        for (int i = 0; i < dueActions.Count; i++)
        {
            RemoveQueuedAction(dueActions[i].sequence);
            ResolveSingleAction(dueActions[i]);
        }

        UpdateView();
    }

    private void ResolveSingleAction(QueuedAction action)
    {
        if (!action.caster.IsAlive)
        {
            LogTimeline($"Turn {currentTurn}: {GetActorName(action.caster)} action canceled (caster defeated).");
            return;
        }

        switch (action.type)
        {
            case ActionType.Block:
                action.caster.ApplyBlock();
                LogTimeline($"Turn {currentTurn}: {action.caster.UnitName} is guarding.");
                return;

            case ActionType.Counter:
                action.caster.ApplyCounter();
                LogTimeline($"Turn {currentTurn}: {action.caster.UnitName} is countering.");
                return;

            case ActionType.Wait:
                LogTimeline($"Turn {currentTurn}: {action.caster.UnitName} waited.");
                return;

            default:
                ResolveAttackAction(action);
                return;
        }
    }

    private void ResolveAttackAction(QueuedAction action)
    {
        if (!action.target.IsAlive)
        {
            LogTimeline($"Turn {currentTurn}: {action.caster.UnitName} {GetActionDisplayName(action)} canceled (target defeated).");
            return;
        }

        bool targetWasBlocking = action.target.HasPendingBlock;
        bool targetWasCountering = action.target.HasPendingCounter;
        string actionName = GetActionDisplayName(action);

        DamageResolution damageResult = action.target.ApplyIncomingAttack(action.amount);

        if (targetWasBlocking || targetWasCountering)
        {
            view.PlayBlockSound();
        }
        else
        {
            view.PlayHitSound();
        }

        string defenseSuffix = targetWasCountering ? " (countered)" : targetWasBlocking ? " (blocked)" : string.Empty;
        LogTimeline(
            $"Turn {currentTurn}: {action.caster.UnitName} used {actionName} on {action.target.UnitName} for {damageResult.damageTaken}.{defenseSuffix}");

        if (targetWasCountering && damageResult.reflectedDamage > 0 && action.caster.IsAlive)
        {
            int reflectedDamage = action.caster.ApplyDamage(damageResult.reflectedDamage);
            LogTimeline($"Turn {currentTurn}: {action.target.UnitName} reflected {reflectedDamage} to {action.caster.UnitName}.");
        }
    }

    private void SelectPlayerAction(ActionType action)
    {
        if (!CanSelectAction(action))
        {
            return;
        }

        if (action == ActionType.Wait)
        {
            playerTurnLockedByWait = true;
            selectedPlayerAction = null;
            LogTimeline($"Turn {currentTurn}: Player waited.");
            view.SetCardHighlight(null);
        }
        else
        {
            selectedPlayerAction = action;
            view.SetCardHighlight(action);
        }

        RefreshPlayerInputUi();
        UpdateView();
    }

    private bool CanSelectAction(ActionType action)
    {
        if (battleEnded || !waitingForPlayerAction || playerTurnLockedByWait)
        {
            return false;
        }

        return IsActionAllowed(action);
    }

    private void TryQueueSelectedPlayerAction(BattleActor target)
    {
        if (!CanQueuePlayerAction(target, out ActionType action, out int manaCost))
        {
            return;
        }

        bool actionQueued = QueuePlayerAction(action, target);
        if (!actionQueued)
        {
            return;
        }

        playerMana -= manaCost;
        selectedPlayerAction = null;
        view.SetCardHighlight(null);
        view.PlayCardSound();

        RefreshPlayerInputUi();
        UpdateView();
    }

    private bool CanQueuePlayerAction(BattleActor target, out ActionType action, out int manaCost)
    {
        action = ActionType.Wait;
        manaCost = 0;

        if (battleEnded || !waitingForPlayerAction || !selectedPlayerAction.HasValue || target == null)
        {
            return false;
        }

        action = selectedPlayerAction.Value;
        if (!IsActionAllowed(action))
        {
            return false;
        }

        manaCost = GetManaCost(action);
        return playerMana >= manaCost;
    }

    private bool QueuePlayerAction(ActionType action, BattleActor target)
    {
        switch (action)
        {
            case ActionType.Attack:
                return QueuePlayerAttack(target, false);

            case ActionType.HeavyAttack:
                return QueuePlayerAttack(target, true);

            case ActionType.Block:
                return QueuePlayerSelfDefense(ActionType.Block, BlockDelay);

            case ActionType.Counter:
                return QueuePlayerSelfDefense(ActionType.Counter, CounterDelay);

            default:
                return false;
        }
    }

    private bool QueuePlayerAttack(BattleActor target, bool isHeavyAttack)
    {
        if (!IsEnemyTargetable(target))
        {
            return false;
        }

        if (isHeavyAttack)
        {
            int heavyDamage = Mathf.Max(1, playerActor.AttackDamage * HeavyAttackDamageMultiplier);
            QueueAction(playerActor, target, ActionType.HeavyAttack, heavyDamage, HeavyAttackDelay);
            LogTimeline($"Turn {currentTurn}: Player queued Heavy Attack for turn {currentTurn + HeavyAttackDelay}.");
            return true;
        }

        QueueAction(playerActor, target, ActionType.Attack, playerActor.AttackDamage, AttackDelay);
        LogTimeline($"Turn {currentTurn}: Player queued Attack for turn {currentTurn + AttackDelay}.");
        return true;
    }

    private bool QueuePlayerSelfDefense(ActionType action, int delay)
    {
        if (!playerActor.IsAlive)
        {
            return false;
        }

        QueueAction(playerActor, playerActor, action, 0, delay);
        LogTimeline($"Turn {currentTurn}: Player queued {action} for turn {currentTurn + delay}.");
        return true;
    }

    private void QueueAction(BattleActor caster, BattleActor target, ActionType type, int amount, int delay, string customActionName = null)
    {
        QueuedAction action = new QueuedAction
        {
            resolveTurn = currentTurn + delay,
            sequence = nextSequence++,
            caster = caster,
            target = target,
            type = type,
            amount = Mathf.Max(0, amount),
            customActionName = customActionName
        };

        queuedActions.Add(action);
    }

    private void RemoveQueuedAction(int sequence)
    {
        for (int i = 0; i < queuedActions.Count; i++)
        {
            if (queuedActions[i].sequence == sequence)
            {
                queuedActions.RemoveAt(i);
                return;
            }
        }
    }

    private void RefreshPlayerInputUi()
    {
        if (!waitingForPlayerAction || playerTurnLockedByWait || battleEnded)
        {
            view.SetCardButtonsEnabled(false, false, false, false, false);
            view.SetTargetButtonsEnabled(false, false, false, false);
            return;
        }

        view.SetCardButtonsEnabled(
            allowAttack && playerMana >= AttackManaCost,
            allowHeavyAttack && playerMana >= HeavyAttackManaCost,
            allowBlock && playerMana >= BlockManaCost,
            allowCounter && playerMana >= CounterManaCost,
            allowWait);

        UpdateTargetButtons();
    }

    private void UpdateTargetButtons()
    {
        if (!waitingForPlayerAction || playerTurnLockedByWait || !selectedPlayerAction.HasValue)
        {
            view.SetTargetButtonsEnabled(false, false, false, false);
            return;
        }

        ActionType action = selectedPlayerAction.Value;
        if (!IsActionAllowed(action) || playerMana < GetManaCost(action))
        {
            view.SetTargetButtonsEnabled(false, false, false, false);
            return;
        }

        if (action == ActionType.Attack || action == ActionType.HeavyAttack)
        {
            view.SetTargetButtonsEnabled(
                IsEnemyTargetable(GetEnemy(0)),
                IsEnemyTargetable(GetEnemy(1)),
                IsEnemyTargetable(GetEnemy(2)),
                false);
            return;
        }

        if (action == ActionType.Block || action == ActionType.Counter)
        {
            view.SetTargetButtonsEnabled(false, false, false, playerActor.IsAlive);
            return;
        }

        view.SetTargetButtonsEnabled(false, false, false, false);
    }

    private bool EvaluateBattleState()
    {
        bool playerDead = !playerActor.IsAlive;
        bool allEnemiesDead = true;

        for (int i = 0; i < enemyActors.Length; i++)
        {
            if (!IsEnemyDefeated(enemyActors[i]))
            {
                allEnemiesDead = false;
                break;
            }
        }

        if (!playerDead && !allEnemiesDead)
        {
            return false;
        }

        if (playerDead && allEnemiesDead)
        {
            EndBattle("Both sides defeated.", false);
            return true;
        }

        bool isVictory = !playerDead;
        EndBattle(isVictory ? "Victory!" : "Defeat.", isVictory);

        if (isVictory)
        {
            int levelIndex = LevelSessionState.SelectedLevelIndex;
            if (levelIndex >= 0)
            {
                LevelProgressManager.MarkLevelCompleted(levelIndex);
            }
        }

        return true;
    }

    private void EndBattle(string resultText, bool isVictory)
    {
        if (battleEnded)
        {
            return;
        }

        battleEnded = true;
        waitingForPlayerAction = false;
        playerTurnLockedByWait = false;
        selectedPlayerAction = null;

        view.SetCardButtonsEnabled(false, false, false, false, false);
        view.SetTargetButtonsEnabled(false, false, false, false);
        view.SetNextTurnEnabled(false);
        view.ShowEndBattleResult(isVictory);

        LogTimeline(resultText);
        UpdateView();
    }

    private void UpdateView()
    {
        view.SetHealth(playerActor, GetEnemy(0), GetEnemy(1), GetEnemy(2));
        view.SetMana(playerMana);
        view.SetTurnText(BuildTurnText());
        view.SetTimelineText(BuildTimelineLogText());
        view.SetUnitStatusTexts(
            BuildQueuedActionsTextForUnit(GetEnemy(0)),
            BuildQueuedActionsTextForUnit(GetEnemy(1)),
            BuildQueuedActionsTextForUnit(GetEnemy(2)),
            BuildQueuedActionsTextForUnit(playerActor));
    }

    private string BuildTurnText()
    {
        if (battleEnded)
        {
            return "Battle complete.";
        }

        if (!waitingForPlayerAction)
        {
            return $"Turn {currentTurn}: Ready (press Next Turn)";
        }

        if (playerTurnLockedByWait)
        {
            return $"Turn {currentTurn}: Wait selected";
        }

        if (selectedPlayerAction.HasValue)
        {
            return $"Turn {currentTurn}: Target for {selectedPlayerAction.Value}";
        }

        return $"Turn {currentTurn}: Select Card";
    }

    private string BuildTimelineLogText()
    {
        if (timelineLogLines.Count == 0)
        {
            return "Timeline:\n(no events yet)";
        }

        StringBuilder builder = new StringBuilder();
        builder.AppendLine("Timeline:");

        for (int i = 0; i < timelineLogLines.Count; i++)
        {
            builder.Append(timelineLogLines[i]);
            if (i < timelineLogLines.Count - 1)
            {
                builder.AppendLine();
            }
        }

        return builder.ToString();
    }

    private string BuildQueuedActionsTextForUnit(BattleActor actor)
    {
        if (actor == null || !actor.gameObject.activeInHierarchy)
        {
            return "(not in battle)";
        }

        List<QueuedAction> unitActions = new List<QueuedAction>();
        for (int i = 0; i < queuedActions.Count; i++)
        {
            if (queuedActions[i].caster == actor)
            {
                unitActions.Add(queuedActions[i]);
            }
        }

        unitActions.Sort((left, right) =>
        {
            int turnCompare = left.resolveTurn.CompareTo(right.resolveTurn);
            return turnCompare != 0 ? turnCompare : left.sequence.CompareTo(right.sequence);
        });

        if (unitActions.Count == 0)
        {
            return "(empty)";
        }

        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < unitActions.Count; i++)
        {
            QueuedAction action = unitActions[i];
            int turnsRemaining = Mathf.Max(0, action.resolveTurn - currentTurn);

            builder.Append(GetActorName(action.caster))
                .Append(" ")
                .Append(GetActionDisplayName(action))
                .Append(" -> ")
                .Append(action.target.UnitName)
                .Append(" In ")
                .Append(turnsRemaining)
                .Append(" Turns");

            if (i < unitActions.Count - 1)
            {
                builder.AppendLine();
            }
        }

        return builder.ToString();
    }

    private void LogTimeline(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            timelineLogLines.Add(message);
        }
    }

    private bool IsEnemyTargetable(BattleActor target)
    {
        return IsActiveEnemy(target) && target.IsAlive;
    }

    private bool IsEnemyDefeated(BattleActor enemy)
    {
        if (!IsActiveEnemy(enemy))
        {
            return true;
        }

        return !enemy.IsAlive;
    }

    private bool IsActiveEnemy(BattleActor enemy)
    {
        return enemy != null && enemy.gameObject.activeInHierarchy;
    }

    private BattleActor GetEnemy(int index)
    {
        if (index < 0 || index >= enemyActors.Length)
        {
            return null;
        }

        return enemyActors[index];
    }

    private int GetManaCost(ActionType action)
    {
        switch (action)
        {
            case ActionType.Attack:
                return AttackManaCost;
            case ActionType.HeavyAttack:
                return HeavyAttackManaCost;
            case ActionType.Block:
                return BlockManaCost;
            case ActionType.Counter:
                return CounterManaCost;
            default:
                return 0;
        }
    }

    private bool IsActionAllowed(ActionType action)
    {
        switch (action)
        {
            case ActionType.Attack:
                return allowAttack;
            case ActionType.HeavyAttack:
                return allowHeavyAttack;
            case ActionType.Block:
                return allowBlock;
            case ActionType.Counter:
                return allowCounter;
            case ActionType.Wait:
                return allowWait;
            default:
                return false;
        }
    }

    private string GetActorName(BattleActor actor)
    {
        if (actor == null)
        {
            return "Unknown";
        }

        return string.IsNullOrWhiteSpace(actor.UnitName) ? actor.name : actor.UnitName;
    }

    private string GetActionDisplayName(QueuedAction action)
    {
        if (!string.IsNullOrWhiteSpace(action.customActionName))
        {
            return action.customActionName;
        }

        return action.type.ToString();
    }

    private void EnsureUIThemeExists()
    {
        if (FindFirstObjectByType<BattleUITheme>() == null)
        {
            gameObject.AddComponent<BattleUITheme>();
        }
    }
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TimelineBattleView : MonoBehaviour
{
    private BattleUITheme cachedTheme;
    private bool themeSearched;
    private readonly Dictionary<Button, ActionType> cardActionMap = new Dictionary<Button, ActionType>();
    [SerializeField] private TMP_Text playerHealthText;
    [SerializeField] private TMP_Text playerManaText;
    [SerializeField] private TMP_Text enemy1HealthText;
    [SerializeField] private TMP_Text enemy2HealthText;
    [SerializeField] private TMP_Text enemy3HealthText;
    [SerializeField] private TMP_Text turnActorText;
    [SerializeField] private TMP_Text timelineText;
    [SerializeField] private TMP_Text enemy1StatusText;
    [SerializeField] private TMP_Text enemy2StatusText;
    [SerializeField] private TMP_Text enemy3StatusText;
    [SerializeField] private TMP_Text playerStatusText;
    [SerializeField] private Button attackCardButton;
    [SerializeField] private Button heavyAttackCardButton;
    [SerializeField] private Button blockCardButton;
    [SerializeField] private Button counterCardButton;
    [SerializeField] private Button waitCardButton;
    [SerializeField] private Button enemy1TargetButton;
    [SerializeField] private Button enemy2TargetButton;
    [SerializeField] private Button enemy3TargetButton;
    [SerializeField] private Button playerTargetButton;
    [SerializeField] private Button nextTurnButton;
    [Header("End Battle UI")]
    [SerializeField] private GameObject endBattlePanel;
    [SerializeField] private Button backToLevelSelectButton;

    private BattleUITheme Theme
    {
        get
        {
            if (!themeSearched)
            {
                cachedTheme = FindFirstObjectByType<BattleUITheme>();
                themeSearched = true;
            }
            return cachedTheme;
        }
    }

    private void Awake()
    {
        cardActionMap[attackCardButton] = ActionType.Attack;
        cardActionMap[heavyAttackCardButton] = ActionType.HeavyAttack;
        cardActionMap[blockCardButton] = ActionType.Block;
        cardActionMap[counterCardButton] = ActionType.Counter;
        cardActionMap[waitCardButton] = ActionType.Wait;
    }

    public void BindButtons(
        UnityAction onSelectAttack,
        UnityAction onSelectHeavyAttack,
        UnityAction onSelectBlock,
        UnityAction onSelectCounter,
        UnityAction onSelectWait,
        UnityAction onTargetEnemy1,
        UnityAction onTargetEnemy2,
        UnityAction onTargetEnemy3,
        UnityAction onTargetPlayer,
        UnityAction onNextTurn)
    {
        attackCardButton.onClick.AddListener(onSelectAttack);
        heavyAttackCardButton.onClick.AddListener(onSelectHeavyAttack);
        blockCardButton.onClick.AddListener(onSelectBlock);
        counterCardButton.onClick.AddListener(onSelectCounter);
        waitCardButton.onClick.AddListener(onSelectWait);
        enemy1TargetButton.onClick.AddListener(onTargetEnemy1);
        enemy2TargetButton.onClick.AddListener(onTargetEnemy2);
        if (enemy3TargetButton != null)
        {
            enemy3TargetButton.onClick.AddListener(onTargetEnemy3);
        }
        playerTargetButton.onClick.AddListener(onTargetPlayer);
        nextTurnButton.onClick.AddListener(onNextTurn);
    }

    public void UnbindButtons(
        UnityAction onSelectAttack,
        UnityAction onSelectHeavyAttack,
        UnityAction onSelectBlock,
        UnityAction onSelectCounter,
        UnityAction onSelectWait,
        UnityAction onTargetEnemy1,
        UnityAction onTargetEnemy2,
        UnityAction onTargetEnemy3,
        UnityAction onTargetPlayer,
        UnityAction onNextTurn)
    {
        attackCardButton.onClick.RemoveListener(onSelectAttack);
        heavyAttackCardButton.onClick.RemoveListener(onSelectHeavyAttack);
        blockCardButton.onClick.RemoveListener(onSelectBlock);
        counterCardButton.onClick.RemoveListener(onSelectCounter);
        waitCardButton.onClick.RemoveListener(onSelectWait);
        enemy1TargetButton.onClick.RemoveListener(onTargetEnemy1);
        enemy2TargetButton.onClick.RemoveListener(onTargetEnemy2);
        if (enemy3TargetButton != null)
        {
            enemy3TargetButton.onClick.RemoveListener(onTargetEnemy3);
        }
        playerTargetButton.onClick.RemoveListener(onTargetPlayer);
        nextTurnButton.onClick.RemoveListener(onNextTurn);
    }

    public void SetCardButtonsEnabled(
        bool attackEnabled,
        bool heavyAttackEnabled,
        bool blockEnabled,
        bool counterEnabled,
        bool waitEnabled)
    {
        attackCardButton.interactable = attackEnabled;
        heavyAttackCardButton.interactable = heavyAttackEnabled;
        blockCardButton.interactable = blockEnabled;
        counterCardButton.interactable = counterEnabled;
        waitCardButton.interactable = waitEnabled;
    }

    public void SetTargetButtonsEnabled(bool enemy1Enabled, bool enemy2Enabled, bool enemy3Enabled, bool playerEnabled)
    {
        SetButtonEnabled(enemy1TargetButton, enemy1Enabled);
        SetButtonEnabled(enemy2TargetButton, enemy2Enabled);
        SetButtonEnabled(enemy3TargetButton, enemy3Enabled);
        SetButtonEnabled(playerTargetButton, playerEnabled);
    }

    public void SetNextTurnEnabled(bool isEnabled)
    {
        nextTurnButton.interactable = isEnabled;
    }

    public void BindEndBattleButtons(UnityAction onBackToLevelSelectPressed)
    {
        if (backToLevelSelectButton != null)
        {
            backToLevelSelectButton.onClick.AddListener(onBackToLevelSelectPressed);
        }
    }

    public void UnbindEndBattleButtons(UnityAction onBackToLevelSelectPressed)
    {
        if (backToLevelSelectButton != null)
        {
            backToLevelSelectButton.onClick.RemoveListener(onBackToLevelSelectPressed);
        }
    }

    public void ShowEndBattleResult(bool isVictory)
    {
        if (endBattlePanel == null) return;

        endBattlePanel.SetActive(true);

        if (Theme != null)
        {
            Theme.ShowBattleResult(endBattlePanel.transform, isVictory);
        }
    }

    public void SetEndBattlePanelVisible(bool isVisible)
    {
        if (endBattlePanel != null)
        {
            endBattlePanel.SetActive(isVisible);
        }
    }

    public void SetHealth(BattleActor player, BattleActor enemy1, BattleActor enemy2, BattleActor enemy3)
    {
        SetText(playerHealthText, FormatHealth(player));
        SetText(enemy1HealthText, FormatHealth(enemy1));
        SetText(enemy2HealthText, FormatHealth(enemy2));
        SetText(enemy3HealthText, FormatHealth(enemy3));

        UpdateHealthBarFill("player", player);
        UpdateHealthBarFill("enemy1", enemy1);
        UpdateHealthBarFill("enemy2", enemy2);
        UpdateHealthBarFill("enemy3", enemy3);
    }

    public void SetCardHighlight(ActionType? action)
    {
        if (Theme == null)
        {
            return;
        }

        if (!action.HasValue)
        {
            Theme.ClearCardSelection();
            return;
        }

        foreach (var kvp in cardActionMap)
        {
            if (kvp.Value == action.Value)
            {
                Theme.SetCardSelected(kvp.Key);
                return;
            }
        }

        Theme.ClearCardSelection();
    }

    public void PlayCardSound()
    {
        if (Theme != null)
        {
            Theme.PlayCardSound();
        }
    }

    public void PlayHitSound()
    {
        if (Theme != null)
        {
            Theme.PlayHitSound();
        }
    }

    public void PlayBlockSound()
    {
        if (Theme != null)
        {
            Theme.PlayArmorSound();
        }
    }

    public void SetMana(int mana)
    {
        SetText(playerManaText, mana.ToString());
    }

    public void SetTurnText(string value)
    {
        SetText(turnActorText, value);
    }

    public void SetTimelineText(string value)
    {
        SetText(timelineText, value);
    }

    public void SetUnitStatusTexts(string enemy1Value, string enemy2Value, string enemy3Value, string playerValue)
    {
        SetText(enemy1StatusText, enemy1Value);
        SetText(enemy2StatusText, enemy2Value);
        SetText(enemy3StatusText, enemy3Value);
        SetText(playerStatusText, playerValue);
    }

    private static string FormatHealth(BattleActor actor)
    {
        if (actor == null || !actor.gameObject.activeInHierarchy)
        {
            return "-";
        }

        return $"{actor.CurrentHealth}/{actor.MaxHealth}";
    }

    private static void SetText(TMP_Text text, string value)
    {
        if (text != null)
        {
            text.text = value;
        }
    }

    private void UpdateHealthBarFill(string key, BattleActor actor)
    {
        if (Theme == null)
        {
            return;
        }

        Image fill = Theme.GetHealthBarFill(key);
        if (fill == null)
        {
            return;
        }

        if (actor == null || !actor.gameObject.activeInHierarchy)
        {
            fill.fillAmount = 0f;
            return;
        }

        fill.fillAmount = actor.MaxHealth > 0 ? (float)actor.CurrentHealth / actor.MaxHealth : 0f;
    }

    private static void SetButtonEnabled(Button button, bool isEnabled)
    {
        if (button != null)
        {
            button.interactable = isEnabled;
        }
    }
}

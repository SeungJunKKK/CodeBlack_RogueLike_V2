using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Player.Components;
using Player.Skills;

namespace Managers
{
    
/// <summary>
/// 증강 풀 관리, 레벨업 시 선택지 제시, 선택 결과 적용을 담당합니다.
/// UI는 ChoicesOfferedEvent를 구독하고 SelectAugment를 호출합니다.
/// </summary>
public class PlayerAugmentManager : MonoBehaviour
{
    [Header("Off Timing")] [SerializeField]
    private float m_OffDelayTiming = 0.8f;

    private Coroutine m_OffDelayRoutine;
    
    [Header("Augment Pool")]
    [SerializeField] private List<AugmentDefinition> m_AugmentPool = new List<AugmentDefinition>();
    [SerializeField] private int m_ChoiceCount = 3;

    [Header("Debug")]
    [SerializeField] private AugmentDefinition m_TestAugment;

    
    
    private PlayerHub m_Hub;
    private readonly List<AugmentDefinition> m_CurrentChoices = new List<AugmentDefinition>();
    private int m_PendingCount;

    public bool IsSelecting { get; private set; }

    public IReadOnlyList<AugmentDefinition> CurrentChoices => m_CurrentChoices;

    public event Action<IReadOnlyList<AugmentDefinition>> ChoicesOfferedEvent;
    public event Action SelectionCompletedEvent;

    // AI작성: Qwen
    /// <summary>선택지를 적용합니다. UI 버튼에서 호출합니다.</summary>
    public void SelectAugment(int index)
    {
        if (!IsSelecting || index < 0 || index >= m_CurrentChoices.Count)
        {
            return;
        }
        ApplyAugment(m_CurrentChoices[index]);
        m_PendingCount = Mathf.Max(0, m_PendingCount - 1);
        IsSelecting = false;
        SelectionCompletedEvent?.Invoke();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPause(false);
        }
        TryOfferChoices();
    }

    // AI작성: Qwen
    /// <summary>증강 유형에 따라 능력치/스킬에 반영합니다.</summary>
    public void ApplyAugment(AugmentDefinition augment)
    {
        if (augment == null || m_Hub == null || m_Hub.SkillCaster == null)
        {
            return;
        }
        switch (augment.AugmentType)
        {
            case EAugmentType.StatModifier:
                ApplyStatAugment(augment);
                break;
            case EAugmentType.SkillGrant:
                m_Hub.SkillCaster.EquipSkill(augment.TargetSkillDefinition);
                break;
            case EAugmentType.SkillUpgrade:
                ApplySkillUpgrade(augment);
                break;
            default:
                throw new NotImplementedException($"unhandled: {augment.AugmentType}");
        }
        Debug.Log($"<color=cyan>[증강] 적용 완료: {augment.AugmentName}</color>");
    }

    private void Awake()
    {
        m_Hub = GetComponent<PlayerHub>();
    }

    private void OnEnable()
    {
        EventBus.Subscribe<PlayerLeveledUpEvent>(OnPlayerLeveledUp);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<PlayerLeveledUpEvent>(OnPlayerLeveledUp);
        if (m_OffDelayRoutine != null)
        {
            StopCoroutine(m_OffDelayRoutine);
            m_OffDelayRoutine = null;
        }
    }

    // AI작성: Qwen
    [ContextMenu("테스트 증강 적용")]
    private void ApplyTestAugment()
    {
        ApplyAugment(m_TestAugment);
    }

    private void OnPlayerLeveledUp(PlayerLeveledUpEvent e)
    {
        m_PendingCount++;
        if (!IsSelecting && m_OffDelayRoutine == null)
        {
            m_OffDelayRoutine = StartCoroutine(OffAfterDelayRoutine());
        }
    }
    // AI작성: Qwen (핵심 알고리즘/디버깅 기여 50% 이상)
    private IEnumerator OffAfterDelayRoutine()
    {
        yield return new WaitForSecondsRealtime(m_OffDelayTiming);
        m_OffDelayRoutine = null;
        TryOfferChoices();
    }
    // AI작성: Qwen
    private void TryOfferChoices()
    {
        if (IsSelecting || m_PendingCount <= 0)
        {
            return;
        }
        if (GameManager.Instance != null && GameManager.Instance.State != EGameState.Playing)
        {
            return;
        }
        
        SurvivorData data = m_Hub != null ? m_Hub.SurvivorData : null;
        if (data == null)
        {
            m_PendingCount = 0;
            Debug.LogWarning("[증강] SurvivorData가 없어 증강 풀을 읽을 수 없습니다.");
            return;
        }
        List<AugmentDefinition> candidates = new List<AugmentDefinition>();
        foreach (AugmentDefinition augment in data.AugmentPool)
        {
            if (augment != null)
            {
                candidates.Add(augment);
            }
        }
        
        if (candidates.Count == 0)
        {
            m_PendingCount = 0;
            Debug.LogWarning("[증강] 증강 풀이 비어 있어 선택지를 제시할 수 없습니다.");
            return;
        }
        m_CurrentChoices.Clear();
        int choiceCount = Mathf.Max(1, data.AugmentChoiceCount);
        int count = Mathf.Min(choiceCount, candidates.Count);
        
        for (int i = 0; i < count; i++)
        {
            int index = UnityEngine.Random.Range(0, candidates.Count);
            m_CurrentChoices.Add(candidates[index]);
            candidates.RemoveAt(index);
        }
        IsSelecting = true;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPause(true);
        }
        ChoicesOfferedEvent?.Invoke(m_CurrentChoices);
    }

    // AI작성: Qwen
    private void ApplyStatAugment(AugmentDefinition augment)
    {
        PlayerStats stats = m_Hub.Stats;
        if (stats == null)
        {
            return;
        }
        CharacterStat target;
        switch (augment.TargetStat)
        {
            case EStatType.MaxHealth:
                target = stats.MaxHealth;
                break;
            case EStatType.Damage:
                target = stats.Damage;
                break;
            case EStatType.MoveSpeed:
                target = stats.MoveSpeed;
                break;
            case EStatType.AttackSpeed:
                target = stats.AttackSpeed;
                break;
            case EStatType.CritChance:
                target = stats.CritChance;
                break;
            case EStatType.CritDamage:
                target = stats.CritDamage;
                break;
            default:
                Debug.LogWarning($"[증강] 지원하지 않는 스탯 타입: {augment.TargetStat}");
                return;
        }
        target.AddModifier(new StatModifier(augment.StatValue, augment.ModType, augment.AugmentName));
    }

    // AI작성: Qwen
    private void ApplySkillUpgrade(AugmentDefinition augment)
    {
        if (augment.TargetSkillDefinition == null)
        {
            return;
        }
        SkillDefinition current = m_Hub.SkillCaster.GetDefinition(augment.TargetSkillDefinition.SlotType);
        if (current == null)
        {
            return;
        }
        SkillDefinition runtimeCopy = Instantiate(current);
        runtimeCopy.DamageMultiplier *= augment.UpgradeMultiplier;
        m_Hub.SkillCaster.EquipSkill(runtimeCopy);
    }
}

}
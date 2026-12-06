using System;
using Player.Components;
using System.Collections.Generic;
using UnityEngine;
using Player.Core;
using Player.Skills;

public class PlayerSkillUI : MonoBehaviour
{
    [SerializeField] private List<SkillSlotUI> skillSlots;
    [SerializeField] private PlayerHub player;

    private SkillCooldownManager cooldownManager;
    private bool isUIInitialized = false;
    private bool isDefendingCached = false;

    
    private void OnEnable()
    {
        EventBus.Subscribe<SkillEquippedEvent>(OnSkillEquipped);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<SkillEquippedEvent>(OnSkillEquipped);
    }
    private void OnSkillEquipped(SkillEquippedEvent e)
    {
        InitSkillUI();
    }
    
    private void Start()
    {
        InitPlayerRef();
        InitSkillUI();
    }

    private void Update()
    {
        if (!isUIInitialized)
        {
            InitPlayerRef();
            InitSkillUI();
        }
        if (player == null || player.CooldownManager == null)
        {
            return;
        }
        if (cooldownManager == null && player.CooldownManager != null)
        {
            cooldownManager = player.CooldownManager;
        }
        if (player.CooldownManager == null)
        {
            return;
        }
        if (player.IsDefending != isDefendingCached)
        {
            isDefendingCached = player.IsDefending;
            UpdateUtilityIcon();
        }
        // 2. 매 프레임 쿨타임 업데이트
        foreach (var slot in skillSlots)
        {
            if (slot == null) continue;

            var skillData = player.CooldownManager.Skills.Find(s => s.Type == slot.SkillType);
            if (skillData != null)
            {
                slot.UpdateCooldown(skillData.CurrentCooldown, skillData.MaxCooldown);
            }
        }
    }

    private void InitPlayerRef()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<PlayerHub>();
        }
        if (player != null)
        {
            cooldownManager = player.CooldownManager;
        }
    }

    // AI작성: Qwen
    private void InitSkillUI()
    {
        if (player == null || player.SkillCaster == null)
        {
            return;
        }
        if (skillSlots == null)
        {
            return;
        }
        if (skillSlots.Count > 0)
        {
            skillSlots[0]?.SetSkill(player.SkillCaster.GetDefinition(ESkillType.Primary_Z)?.Icon);
        }
        if (skillSlots.Count > 1)
        {
            skillSlots[1]?.SetSkill(player.SkillCaster.GetDefinition(ESkillType.Secondary_X)?.Icon);
        }
        if (skillSlots.Count > 2)
        {
            skillSlots[2]?.SetSkill(player.SkillCaster.GetDefinition(ESkillType.Utility_C)?.Icon);
        }
        if (skillSlots.Count > 3)
        {
            skillSlots[3]?.SetSkill(player.SkillCaster.GetDefinition(ESkillType.Ultimate_V)?.Icon);
        }
        isDefendingCached = player.IsDefending;
        UpdateUtilityIcon();
        isUIInitialized = true;
    }

    private void UpdateUtilityIcon()
    {
        if (player == null || player.SkillCaster == null || skillSlots == null)
        {
            return;
        }
        SkillDefinition definition = player.SkillCaster.GetDefinition(ESkillType.Utility_C);
        if (definition == null)
        {
            return;
        }
        Sprite icon = (player.IsDefending && definition.AltIcon != null) ? definition.AltIcon : definition.Icon;
        foreach (var slot in skillSlots)
        {
            if (slot != null && slot.SkillType == ESkillType.Utility_C)
            {
                slot.SetSkill(icon);
            }
        }
    }
}
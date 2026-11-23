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

    private void InitSkillUI()
    {
        if (player == null) return;

        SurvivorData data = player.SurvivorData;
        if (data == null || skillSlots == null) return;

        // SkillSlotUI 개수에 맞춰 SkillDefinition 아이콘 할당
        if (skillSlots.Count > 0) skillSlots[0]?.SetSkill(data.PrimarySkillDefinition?.Icon);
        if (skillSlots.Count > 1) skillSlots[1]?.SetSkill(data.SecondarySkillDefinition?.Icon);
        if (skillSlots.Count > 2) skillSlots[2]?.SetSkill(data.UtilitySkillDefinition?.Icon);
        if (skillSlots.Count > 3) skillSlots[3]?.SetSkill(data.UltimateSkillDefinition?.Icon);
        if (skillSlots.Count > 4) skillSlots[4]?.SetSkill(data.StrengthenedUltimateSkillDefinition?.Icon);

        isDefendingCached = player.IsDefending;
        UpdateUtilityIcon();
        
        isUIInitialized = true;
    }
    private void UpdateUtilityIcon()
    {
        SurvivorData data = player.SurvivorData;
        if (data == null || skillSlots == null) return;

        SkillDefinition definition = data.UtilitySkillDefinition;
        if (definition == null) return;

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
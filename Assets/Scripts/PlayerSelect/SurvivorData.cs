using System.Collections.Generic;
using UnityEngine;
using Player.Skills;

[CreateAssetMenu(fileName = "New Survivor", menuName = "Player/Survivor Data")]
public class SurvivorData : ScriptableObject
{
    [Header("Basic Info")]
    public string SurvivorName;
    [TextArea] public string Description;

    [Header("In-Game Prefab & UI")]
    public GameObject PlayerPrefab; // 실제 게임에서 스폰될  프리팹
    public Sprite SelectSprite;     // 선택창 포드 안에 보여질 도트 이미지
    public RuntimeAnimatorController SelectAnimController;

    [Header("Skills (Z, X, C, V)")]
    public SkillDefinition PrimarySkillDefinition;
    public SkillDefinition SecondarySkillDefinition;
    public SkillDefinition UtilitySkillDefinition;
    public SkillDefinition UltimateSkillDefinition;

    [Header("Strengthened / Alternate Skills")]
    [Tooltip("에인션트 셉터 획득 시 강화되는 궁극기나, 교체 가능한 대체 스킬을 넣습니다.")]
    public SkillDefinition StrengthenedUltimateSkillDefinition;

   
    [Header("Base Stats (기본 능력치)")]
    public float BaseMaxHealth = 110f;
    public float BaseHealthRegen = 0.6f;
    public float BaseDamage = 12f;
    public float BaseArmor = 0f;
    public float BaseMoveSpeed = 1.3f;
    public float BaseAttackSpeed = 2f;
    public float BaseCritChance = 0.1f;
    public float BaseCritDamage = 2.0f;

    [Header("Level Up Stats (레벨당 상승치)")]
    public float HealthPerLevel = 32f;
    public float HealthRegenPerLevel = 0.12f;
    public float DamagePerLevel = 3f;
    public float ArmorPerLevel = 2f;
    
    [Header("Augment Pool")]
    public List<AugmentDefinition> AugmentPool = new List<AugmentDefinition>();
    public int AugmentChoiceCount = 3;
}
using UnityEngine;
using Player.Skills;

/// <summary>
/// QWEN CODE 
/// 증강 유형. 능력치 변경 / 스킬 획득 / 스킬 강화.
/// </summary>
public enum EAugmentType
{
    StatModifier,
    SkillGrant,
    SkillUpgrade
}

/// <summary>
/// ScriptableObject : 증강 데이터의 출처.
/// 기획자가 에디터에서 생성·편집한다.
/// </summary>
[CreateAssetMenu(fileName = "AugmentDefinition", menuName = "Player/Augment Definition")]
public class AugmentDefinition : ScriptableObject
{
    [Header("Augment Info")]
    public string AugmentName;
    [TextArea] public string Description;
    public Sprite Icon;
    public EAugmentType AugmentType;

    [Header("Stat Modifier (능력치 변경형)")]
    public EStatType TargetStat;
    public float StatValue;
    public StatModType ModType = StatModType.PercentAdd;

    [Header("Skill (스킬 획득형 / 강화형)")]
    public SkillDefinition TargetSkillDefinition;
    [Tooltip("스킬 강화형: 현재 데미지 배율에 곱해지는 값")]
    public float UpgradeMultiplier = 1.2f;
}
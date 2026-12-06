using Player.Core;
using Player.Skills;

/// <summary>
/// 플레이어 레벨업 시 발행. 증강 선택 진입 트리거.
/// </summary>
public struct PlayerLeveledUpEvent
{
    public int Level;
}

/// <summary>
/// 스킬 장착/교체 시 발행. 스킬 UI 아이콘 갱신 트리거.
/// </summary>
public struct SkillEquippedEvent
{
    public ESkillType Slot;
    public SkillDefinition Definition;
}
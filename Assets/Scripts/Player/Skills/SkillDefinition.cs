using Player.Core;
using UnityEngine;

namespace Player.Skills
{
    // QWEN : 핵심 알고리즘 작성
    /// <summary>
    /// 스캔 판정 방식 종류 
    /// </summary>
    public enum EScanType
    {
        None,
        LinearSingle,
        LinearMulti,
        BoxDirection,
        BoxOverlap,
        CircleOverlap,
        Projectile
    }
    
    /// <summary>
    /// ScriptableObject : 스킬 데이터의 출처
    /// 슬롯, 이펙트,수치,모듈 참조 관리  
    /// </summary>
    [CreateAssetMenu(fileName = "SkillDefinition", menuName = "Player/Skill Definition")]
    public class SkillDefinition : ScriptableObject
    {
        [Header("Skill Info")]
        public ESkillType SlotType;
        public string SkillName;
        [TextArea] public string Description;
        public Sprite Icon;
        public Sprite AltIcon;
        
        [Header("Module")]
        public GameObject SkillModulePrefab;

        [Header("Timing")]
        public float BaseDuration = 0.4f;
        public float CooldownOverride = -1f;
        public float ActionTriggerRatio = 0.5f;
        
        [Header("Presentation")]
        public string AnimationName;
        public string AltAnimationName;
        public string SFXAddress;
        public GameObject DustPrefab;
        
        [Header("Combat Data")]
        public EScanType ScanType = EScanType.None;
        public float DamageMultiplier = 1f;
        public float Range = 30f;
        public Vector2 HitboxOffset = Vector2.zero;
        public Vector2 HitboxSize = Vector2.zero;
        public float KnockbackForce = 0.1f;
        public float KnockbackUpwardForce = 0f;
        public float HitShakeForceOnHit = 0.01f;
        public float HitShakeForceOnMiss = 0.01f;
        public float HitStopDuration = 0.05f;

        [Header("Shield Stance (Optional)")]
        public float MoveSpeedModifier = 0f;
        public StatModType MoveSpeedModType = StatModType.PercentAdd;
        public float AttackSpeedModifier = 0f;
        public StatModType AttackSpeedModType = StatModType.PercentAdd;
        public string ModifierSource = "ShieldStance";
        public string BlockSFXAddress;
        
        [Header("Projectile Optional")]
        public GameObject ProjectilePrefab;
        
        // QWEN : 핵심 알고리즘 작성 (디버깅)
        /// <summary>
        /// 스킬 모듈 프리팹에서 모듈 템플릿 컴포넌트를 가져옵니다.
        /// </summary>
        public PlayerSkillModule GetModuleTemplate()
        {
            if (SkillModulePrefab == null)
            {
                return null;
            }
            return SkillModulePrefab.GetComponent<PlayerSkillModule>();
        }
    }
}
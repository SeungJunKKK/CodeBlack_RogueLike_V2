using System;
using System.Collections.Generic;
using UnityEngine;

namespace Player.Core
{
    public enum ESkillType
    {
        Primary_Z,
        Secondary_X,
        Utility_C,
        Ultimate_V
    }

    public class SkillCooldownManager : MonoBehaviour
    {
        [Serializable]
        public class SkillData
        {
            public ESkillType Type;
            public float MaxCooldown;
            [HideInInspector] public float CurrentCooldown;
        }

        [Header("Skill Cooldown Settings")] public List<SkillData> Skills = new List<SkillData>();

        //UI 직접 구독 
        public event Action<ESkillType, float, float> OnSkillCooldownChanged;

        private void Start()
        {
            if (Skills.Count == 0)
            {
                Skills.Add(new SkillData { Type = ESkillType.Primary_Z, MaxCooldown = 0.5f });
                Skills.Add(new SkillData { Type = ESkillType.Secondary_X, MaxCooldown = 3.0f });
                Skills.Add(new SkillData { Type = ESkillType.Utility_C, MaxCooldown = 1.0f });
                Skills.Add(new SkillData { Type = ESkillType.Ultimate_V, MaxCooldown = 30.0f });
            }
        }

        private void Update()
        {
            foreach (var skill in Skills)
            {
                if (skill.CurrentCooldown > 0f)
                {
                    skill.CurrentCooldown -= Time.deltaTime;

                    if (skill.CurrentCooldown <= 0f)
                    {
                        skill.CurrentCooldown = 0f;
                    }

                    OnSkillCooldownChanged?.Invoke(skill.Type, skill.CurrentCooldown, skill.MaxCooldown);
                }
            }
        }
        
      
        
        public bool IsSkillReady(ESkillType type)
        {
            var skill = Skills.Find(s => s.Type == type);
            return skill != null && skill.CurrentCooldown <= 0f;
        }

        // AI작성 : 쿨다운 재정의 미적용 결함 수정 
        public void UseSkill(ESkillType type, float cooldownOverride = -1f)
        {
            var skill = Skills.Find(s => s.Type == type);
            if (skill != null && skill.CurrentCooldown <= 0f)
            {
                if (cooldownOverride >= 0f)
                {
                    skill.MaxCooldown = cooldownOverride;
                }
                skill.CurrentCooldown = skill.MaxCooldown;
                OnSkillCooldownChanged?.Invoke(skill.Type, skill.CurrentCooldown, skill.MaxCooldown);
            }
        }
        
        /// <summary>
        /// 모든 스킬의 쿨다운을 초기화합니다. 밴딧 소등의 처치 보상 경로입니다.
        /// </summary>
        public void ResetAllCooldowns()
        {
            foreach (SkillData skill in Skills)
            {
                skill.CurrentCooldown = 0f;
                OnSkillCooldownChanged?.Invoke(skill.Type, skill.CurrentCooldown, skill.MaxCooldown);
            }
        }
    }
}
using System.Collections.Generic;
using Player.Components;
using Player.Core;
using UnityEngine;

namespace Player.Skills
{
    /// <summary>
    /// 장착된 스킬 정의를 관리하고, 필요 시 스킬 모듈을 플레이어 허브에 부착합니다.
    /// </summary>
    public class PlayerSkillCaster : MonoBehaviour
    {
        private readonly List<SkillDefinition> m_EquippedSkills = new List<SkillDefinition>();

        private PlayerHub m_Hub;
        private readonly Dictionary<ESkillType, PlayerSkillModule> m_ModuleMap =
            new Dictionary<ESkillType, PlayerSkillModule>();

        // QWEN : 핵심 알고리즘 작성
        /// <summary>
        /// 허브를 연결하고 장착된 스킬 모듈을 부착합니다.
        /// </summary>
        public void Initialize(PlayerHub hub)
        {
            m_Hub = hub;
            LoadSurvivorSkills();
            AttachAll();
        }
        
        // QWEN : 핵심 알고리즘 작성
        /// <summary>
        /// 슬롯에 장착된 스킬 정의를 반환합니다.
        /// </summary>
        public SkillDefinition GetDefinition(ESkillType slot)
        {
            return m_EquippedSkills.Find(skill => skill != null && skill.SlotType == slot);
        }
        // QWEN : 핵심 알고리즘 작성
        /// <summary>
        /// 슬롯에 해당하는 스킬 상태를 생성합니다.
        /// 모듈이 없으면 먼저 부착합니다.
        /// </summary>
        public IState CreateState(ESkillType slot)
        {
            PlayerSkillModule module = GetOrAttachModule(slot);

            if (module == null)
            {
                return null;
            }

            return module.CreateState();
        }
        // QWEN : 핵심 알고리즘 작성
        /// <summary>
        /// 스킬 정의를 장착합니다. 같은 슬롯이 있으면 교체합니다.
        /// </summary>
        public void EquipSkill(SkillDefinition definition)
        {
            if (definition == null)
            {
                return;
            }

            int index = m_EquippedSkills.FindIndex(skill => skill != null && skill.SlotType == definition.SlotType);
            if (index >= 0)
            {
                if (definition.SlotType == ESkillType.Utility_C)
                {
                    ReleaseDefenseStance(m_EquippedSkills[index]);
                }
                m_EquippedSkills[index] = definition;
            }
            else
            {
                m_EquippedSkills.Add(definition);
            }

            Attach(definition);
            EventBus.Publish(new SkillEquippedEvent{Slot = definition.SlotType,Definition = definition});
        }
        
        // QWEN : 핵심 알고리즘 작성
        private void LoadSurvivorSkills()
        {
            SurvivorData data = m_Hub.SurvivorData;
            if (data == null)
            {
                Debug.LogError("[PlayerSkillCaster] SurvivorData가 연결되지 않았습니다.");
                return;
            }

            m_EquippedSkills.Clear();
            m_EquippedSkills.Add(data.PrimarySkillDefinition);
            m_EquippedSkills.Add(data.SecondarySkillDefinition);
            m_EquippedSkills.Add(data.UtilitySkillDefinition);
            m_EquippedSkills.Add(data.UltimateSkillDefinition);
        }
        // QWEN : 핵심 알고리즘 작성
        private void AttachAll()
        {
            foreach (var definition in m_EquippedSkills)
            {
                if (definition != null)
                {
                    Attach(definition);
                }
            }
        }
        // QWEN : 핵심 알고리즘 작성
        private PlayerSkillModule GetOrAttachModule(ESkillType slot)
        {
            if (m_ModuleMap.TryGetValue(slot, out PlayerSkillModule module) && module != null)
            {
                return module;
            }

            SkillDefinition definition = GetDefinition(slot);

            if (definition == null)
            {
                return null;
            }

            return Attach(definition);
        }
        
        // AI작성: QWEN
        /// <summary>
        /// 유틸리티 스킬 교체 시 이전 스킬이 부여한 방어 자세를 해제합니다.
        /// </summary>
        private void ReleaseDefenseStance(SkillDefinition previous)
        {
            if (previous == null || m_Hub == null || !m_Hub.IsDefending)
            {
                return;
            }
            m_Hub.IsDefending = false;
            m_Hub.Stats.MoveSpeed.RemoveAllModifiersFromSource(previous.ModifierSource);
            m_Hub.Stats.AttackSpeed.RemoveAllModifiersFromSource(previous.ModifierSource);
            Debug.Log("<color=blue>[스킬 교체] 방어 자세 해제: 유틸리티 스킬 변경</color>");
        }
        
        
        // QWEN : 핵심 알고리즘 작성
        private PlayerSkillModule Attach(SkillDefinition definition)
        {
            if (m_Hub == null || definition == null)
            {
                return null;
            }

            PlayerSkillModule template = definition.GetModuleTemplate();

            if (template == null)
            {
                Debug.LogError($"[PlayerSkillCaster] 스킬 모듈 템플릿을 찾을 수 없습니다: {definition.SkillName}");
                return null;
            }

            if (m_ModuleMap.TryGetValue(definition.SlotType, out PlayerSkillModule oldModule) && oldModule != null)
            {
                Destroy(oldModule);
            }

            PlayerSkillModule module = m_Hub.gameObject.AddComponent(template.GetType()) as PlayerSkillModule;

            if (module == null)
            {
                Debug.LogError($"[PlayerSkillCaster] 모듈 부착 실패: {template.GetType().Name}");
                return null;
            }

            module.Initialize(m_Hub, definition);
            m_ModuleMap[definition.SlotType] = module;

            return module;
        }
    }
}
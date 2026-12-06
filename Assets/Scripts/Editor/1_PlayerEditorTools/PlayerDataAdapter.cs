#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Player.Skills;
using Player.Components;

namespace Editor._1_PlayerEditorTools
{
    /// <summary> 
    /// QWEN 작성 : 에디터 UI와 SurvivorData 사이의 편집 어댑터.
    /// UI는 이 어댑터를 통해서만 데이터를 수정하고 저장한다.
    /// </summary>
    public class PlayerDataAdapter
    {
        private SurvivorData m_Target;
        private SerializedObject m_SerializedObject;
        private SkillDefinition m_Definition;
        private SerializedObject m_DefinitionSerialized;
        private GameObject m_PrefabAsset;
        private PlayerHub m_Hub;
        private SerializedObject m_HubSerialized;
        
        
        public SurvivorData Target => m_Target;
        public SkillDefinition Definition => m_Definition;
        
        public bool HasTarget => m_Target != null;
        public bool HasDefinition => m_Definition != null;
        public bool HasHub => m_Hub != null;
        
        // AI작성: QWEN
        /// <summary>편집할 스킬 정의를 로드한다.</summary>
        public void LoadDefinition(SkillDefinition target)
        {
            m_Definition = target;
            m_DefinitionSerialized = target != null ? new SerializedObject(target) : null;
        }

        // AI작성: QWEN
        public void UpdateDefinition()
        {
            m_DefinitionSerialized?.Update();
        }

        // AI작성: QWEN
        public SerializedProperty FindDefinitionProperty(string propertyName)
        {
            return m_DefinitionSerialized?.FindProperty(propertyName);
        }

        // AI작성: QWEN
        public void ApplyDefinition()
        {
            m_DefinitionSerialized?.ApplyModifiedProperties();
        }

        // AI작성: QWEN
        public void SaveDefinition()
        {
            if (m_Definition == null)
            {
                return;
            }
            ApplyDefinition();
            EditorUtility.SetDirty(m_Definition);
            AssetDatabase.SaveAssets();
        }
        
        // QWEN : 핵심 알고리즘 작성
        /// <summary>편집 대상 캐릭터를 로드한다.</summary>
        public void Load(SurvivorData target)
        {
            m_Target = target;
            m_SerializedObject = target != null ? new SerializedObject(target) : null;
        }
        // QWEN : 핵심 알고리즘 작성
        /// <summary>프리팹 에셋의 허브 컴포넌트를 편집 대상으로 로드한다.</summary>
        public void LoadHub(GameObject prefabAsset)
        {
            m_PrefabAsset = prefabAsset;
            m_Hub = prefabAsset != null ? prefabAsset.GetComponent<PlayerHub>() : null;
            m_HubSerialized = m_Hub != null ? new SerializedObject(m_Hub) : null;
        }

        
        // QWEN : 핵심 알고리즘 작성
        /// <summary>대상 에셋의 최신 값을 직렬화 객체에 동기화한다.</summary>
        public void Update()
        {
            m_SerializedObject?.Update();
        }
        public void UpdateHub()
        {
            m_HubSerialized?.Update();
        }

        // QWEN : 핵심 알고리즘 작성
        /// <summary>필드명으로 직렬화 프로퍼티를 찾는다. 호출부는 nameof를 사용한다.</summary>
        public SerializedProperty FindProperty(string propertyName)
        {
            return m_SerializedObject?.FindProperty(propertyName);
        }
        
        public SerializedProperty FindHubProperty(string propertyName)
        {
            return m_HubSerialized?.FindProperty(propertyName);
        }

        
        // QWEN : 핵심 알고리즘 작성
        /// <summary>변경 사항을 대상 객체에 적용한다.</summary>
        public void Apply()
        {
            m_SerializedObject?.ApplyModifiedProperties();
        }
        public void ApplyHub()
        {
            m_HubSerialized?.ApplyModifiedProperties();
        }

        // QWEN : 핵심 알고리즘 작성
        /// <summary>변경 사항을 에셋에 기록한다.</summary>
        public void Save()
        {
            if (m_Target == null)
            {
                return;
            }
            Apply();
            EditorUtility.SetDirty(m_Target);
            AssetDatabase.SaveAssets();
        }
        
        public void SaveHub()
        {
            if (m_PrefabAsset == null || m_Hub == null)
            {
                return;
            }
            ApplyHub();
            EditorUtility.SetDirty(m_PrefabAsset);
            AssetDatabase.SaveAssets();
        }
    }
}
#endif
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Player.Skills;
using Player.Components;

namespace Editor._1_PlayerEditorTools
{
    /// <summary>
    /// QWEN 작성 : 종합 플레이어 에디터 툴. 캐릭터 데이터 생성, 편집, 검증을 한 창에서 수행한다.
    /// </summary>
    public class PlayerEditorWindow : EditorWindow
    {
        private const string k_WindowTitle = "플레이어 에디터";
        private const float k_ListWidth = 180f;
        private const float k_PanelHeight = 160f;
        private const int k_TabBasicInfo = 0;
        private const int k_TabStats = 1;
        private const int k_TabSkills = 2;
        private const int k_TabSkillDefinition = 3;
        private const int k_TabSoundVFX = 4;
        
        private static readonly string[] TabNames = { "기본 정보", "능력치", "스킬·증강","스킬 정의", "사운드·이펙트"};
        private static readonly string[] BaseStatFields =
        {
            nameof(SurvivorData.BaseMaxHealth),
            nameof(SurvivorData.BaseHealthRegen),
            nameof(SurvivorData.BaseDamage),
            nameof(SurvivorData.BaseArmor),
            nameof(SurvivorData.BaseMoveSpeed),
            nameof(SurvivorData.BaseAttackSpeed),
            nameof(SurvivorData.BaseCritChance),
            nameof(SurvivorData.BaseCritDamage)
        };
        private static readonly string[] GrowthStatFields =
        {
            nameof(SurvivorData.HealthPerLevel),
            nameof(SurvivorData.HealthRegenPerLevel),
            nameof(SurvivorData.DamagePerLevel),
            nameof(SurvivorData.ArmorPerLevel)
        };

        private PlayerDataAdapter m_Adapter;
        private readonly List<SurvivorData> m_Characters = new List<SurvivorData>();
        private readonly List<ContentIssue> m_Issues = new List<ContentIssue>();
        private readonly List<SkillDefinition> m_Definitions = new List<SkillDefinition>();
        private int m_SelectedIndex = -1;
        private int m_DefinitionIndex = -1;
        private int m_TabIndex;
        private bool m_IsValidated;
        private Vector2 m_ListScroll;
        private Vector2 m_ContentScroll;
        private Vector2 m_PanelScroll;
       
        private static readonly string[] DefInfoFields =
        {
            nameof(SkillDefinition.SkillName), nameof(SkillDefinition.Description), nameof(SkillDefinition.SlotType),
            nameof(SkillDefinition.Icon), nameof(SkillDefinition.AltIcon), nameof(SkillDefinition.SkillModulePrefab)
        };
        private static readonly string[] DefTimingFields =
        {
            nameof(SkillDefinition.BaseDuration), nameof(SkillDefinition.CooldownOverride), nameof(SkillDefinition.ActionTriggerRatio)
        };
        private static readonly string[] DefPresentFields =
        {
            nameof(SkillDefinition.AnimationName), nameof(SkillDefinition.AltAnimationName),
            nameof(SkillDefinition.SFXAddress), nameof(SkillDefinition.DustPrefab)
        };
        private static readonly string[] DefCombatFields =
        {
            nameof(SkillDefinition.ScanType), nameof(SkillDefinition.DamageMultiplier), nameof(SkillDefinition.Range),
            nameof(SkillDefinition.HitboxOffset), nameof(SkillDefinition.HitboxSize), nameof(SkillDefinition.KnockbackForce),
            nameof(SkillDefinition.KnockbackUpwardForce), nameof(SkillDefinition.HitShakeForceOnHit),
            nameof(SkillDefinition.HitShakeForceOnMiss), nameof(SkillDefinition.HitStopDuration)
        };
        private static readonly string[] DefShieldFields =
        {
            nameof(SkillDefinition.MoveSpeedModifier), nameof(SkillDefinition.MoveSpeedModType),
            nameof(SkillDefinition.AttackSpeedModifier), nameof(SkillDefinition.AttackSpeedModType),
            nameof(SkillDefinition.ModifierSource), nameof(SkillDefinition.BlockSFXAddress)
        };
        
        private static readonly string[] HubSfxFields =
        {
            nameof(PlayerHub.Z_SFXAddress), nameof(PlayerHub.X_SFXAddress), nameof(PlayerHub.C_SFXAddress),
            nameof(PlayerHub.V_SFXAddress), nameof(PlayerHub.VStrengthened_SFXAddress),
            nameof(PlayerHub.Jump_SFXAddress), nameof(PlayerHub.Dash_SFXAddress), nameof(PlayerHub.DustAddress)
        };
        private static readonly string[] HubVFXFields = { nameof(PlayerHub.m_ShieldSlamDustPrefab) };
        
        private static readonly string[] DefProjectileFields = { nameof(SkillDefinition.ProjectilePrefab) };
        
        
        // QWEN : 핵심 알고리즘 작성
        [MenuItem("Tools/CodeBlack/플레이어 에디터")]
        public static void Open()
        {
            PlayerEditorWindow window = GetWindow<PlayerEditorWindow>(k_WindowTitle);
            window.Show();
        }
        // QWEN : 핵심 알고리즘 작성
        /// <summary>창 닫기 시 저장 확인 대화상자에서 저장을 선택하면 호출된다.</summary>
        public override void SaveChanges()
        {
            SaveCurrent();
            base.SaveChanges();
        }
        // QWEN : 핵심 알고리즘 작성
        private void OnEnable()
        {
            m_Adapter = new PlayerDataAdapter();
            m_Issues.Clear();
            saveChangesMessage = "저장하지 않은 변경 사항이 있습니다. 저장하시겠습니까?";
            RefreshCharacterList();
            RefreshDefinitionList();
        }
        // QWEN : 핵심 알고리즘 작성
        private void OnGUI()
        {
            DrawToolbar();
            EditorGUILayout.BeginHorizontal();
            DrawCharacterList();
            DrawTabArea();
            EditorGUILayout.EndHorizontal();
            DrawValidationPanel();
        }
        // QWEN : 핵심 알고리즘 작성
        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("새 플레이어 생성", EditorStyles.toolbarButton))
            {
                CreateNewPlayer();
            }
            GUILayout.FlexibleSpace();
            GUI.enabled = m_Adapter.HasTarget;
            if (GUILayout.Button("저장", EditorStyles.toolbarButton))
            {
                SaveCurrent();
            }
            if (GUILayout.Button("검증 실행", EditorStyles.toolbarButton))
            {
                ValidateCurrent();
            }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();
        }
        // QWEN : 핵심 알고리즘 작성
        private void DrawCharacterList()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(k_ListWidth));
            EditorGUILayout.LabelField("캐릭터 목록", EditorStyles.boldLabel);
            m_ListScroll = EditorGUILayout.BeginScrollView(m_ListScroll);
            string[] names = new string[m_Characters.Count];
            for (int i = 0; i < m_Characters.Count; i++)
            {
                SurvivorData data = m_Characters[i];
                names[i] = string.IsNullOrEmpty(data.SurvivorName) ? data.name : data.SurvivorName;
            }
            int newIndex = GUILayout.SelectionGrid(m_SelectedIndex, names, 1);
            if (newIndex != m_SelectedIndex)
            {
                SelectCharacter(newIndex);
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }
        // QWEN : 핵심 알고리즘 작성
        private void DrawTabArea()
        {
            EditorGUILayout.BeginVertical();
            if (!m_Adapter.HasTarget)
            {
                EditorGUILayout.HelpBox("좌측 목록에서 캐릭터를 선택하거나 새 플레이어를 생성하세요.", MessageType.Info);
                EditorGUILayout.EndVertical();
                return;
            }
            m_TabIndex = GUILayout.Toolbar(m_TabIndex, TabNames);
            m_ContentScroll = EditorGUILayout.BeginScrollView(m_ContentScroll);
            m_Adapter.Update();
            EditorGUI.BeginChangeCheck();
            switch (m_TabIndex)
            {
                case k_TabBasicInfo:
                    DrawBasicInfoTab();
                    break;
                case k_TabStats:
                    DrawStatsTab();
                    break;
                case k_TabSkills:
                    DrawSkillTab();
                    break;
                case k_TabSkillDefinition:
                    DrawSkillDefinitionTab();
                    break;
                case k_TabSoundVFX:
                    DrawSoundVfxTab();
                    break;
                
                default:
                    throw new NotImplementedException($"unhandled tab: {m_TabIndex}");
            }
            if (EditorGUI.EndChangeCheck())
            {
                m_Adapter.Apply();
                hasUnsavedChanges = true;
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }
        
        private void DrawSoundVfxTab()
        {
            if (!m_Adapter.HasHub)
            {
                EditorGUILayout.HelpBox("플레이어 프리팹이 없거나 PlayerHub를 찾을 수 없습니다. 기본 정보 탭에서 프리팹을 연결하세요.", MessageType.Warning);
                return;
            }
            EditorGUILayout.HelpBox("스킬별 효과음·더스트·투사체 참조는 '스킬 정의' 탭에서 편집합니다.", MessageType.Info);
            m_Adapter.UpdateHub();
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.LabelField("어드레서블 효과음 주소", EditorStyles.boldLabel);
            foreach (string fieldName in HubSfxFields)
            {
                EditorGUILayout.PropertyField(m_Adapter.FindHubProperty(fieldName));
            }
            EditorGUILayout.LabelField("이펙트 참조", EditorStyles.boldLabel);
            foreach (string fieldName in HubVFXFields)
            {
                EditorGUILayout.PropertyField(m_Adapter.FindHubProperty(fieldName));
            }
            if (EditorGUI.EndChangeCheck())
            {
                m_Adapter.ApplyHub();
                hasUnsavedChanges = true;
            }
            if (GUILayout.Button("프리팹 열기"))
            {
                AssetDatabase.OpenAsset(m_Adapter.Target.PlayerPrefab);
            }
        }
        
        // AI작성: 자비스 프로토콜 (핵심 알고리즘/디버깅 기여 50% 이상)
        private void DrawSkillDefinitionTab()
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("새 스킬 정의", EditorStyles.miniButton, GUILayout.Width(90)))
            {
                CreateNewSkillDefinition();
            }
            string[] names = new string[m_Definitions.Count];
            for (int i = 0; i < m_Definitions.Count; i++)
            {
                names[i] = m_Definitions[i] != null ? m_Definitions[i].name : "(없음)";
            }
            int newIndex = EditorGUILayout.Popup(m_DefinitionIndex, names);
            if (newIndex != m_DefinitionIndex)
            {
                m_DefinitionIndex = newIndex;
                if (m_DefinitionIndex >= 0 && m_DefinitionIndex < m_Definitions.Count)
                {
                    m_Adapter.LoadDefinition(m_Definitions[m_DefinitionIndex]);
                }
            }
            EditorGUILayout.EndHorizontal();

            if (!m_Adapter.HasDefinition)
            {
                EditorGUILayout.HelpBox("편집할 스킬 정의를 선택하거나 새로 생성하세요.", MessageType.Info);
                return;
            }
            m_Adapter.UpdateDefinition();
            EditorGUI.BeginChangeCheck();
            DrawDefinitionGroup("기본", DefInfoFields);
            DrawDefinitionGroup("타이밍", DefTimingFields);
            DrawDefinitionGroup("연출", DefPresentFields);
            DrawDefinitionGroup("전투 수치", DefCombatFields);
            DrawDefinitionGroup("방패 자세", DefShieldFields);
            DrawDefinitionGroup("투사체", DefProjectileFields);
            if (EditorGUI.EndChangeCheck())
            {
                m_Adapter.ApplyDefinition();
                EditorUtility.SetDirty(m_Adapter.Definition);
                hasUnsavedChanges = true;
            }
        }

        // AI작성: 자비스 프로토콜 (핵심 알고리즘/디버깅 기여 50% 이상)
        private void DrawDefinitionGroup(string title, string[] fieldNames)
        {
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            foreach (string fieldName in fieldNames)
            {
                EditorGUILayout.PropertyField(m_Adapter.FindDefinitionProperty(fieldName));
            }
        }

        // AI작성: 자비스 프로토콜 (핵심 알고리즘/디버깅 기여 50% 이상)
        private void RefreshDefinitionList()
        {
            m_Definitions.Clear();
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(SkillDefinition)}");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                SkillDefinition definition = AssetDatabase.LoadAssetAtPath<SkillDefinition>(path);
                if (definition != null)
                {
                    m_Definitions.Add(definition);
                }
            }
            if (m_DefinitionIndex >= m_Definitions.Count)
            {
                m_DefinitionIndex = -1;
            }
        }
        
        private void CreateNewSkillDefinition()
        {
            string path = EditorUtility.SaveFilePanelInProject("새 스킬 정의 생성", "NewSkill", "asset", "생성할 위치를 선택하세요.");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }
            SkillDefinition definition = CreateInstance<SkillDefinition>();
            AssetDatabase.CreateAsset(definition, path);
            AssetDatabase.SaveAssets();
            RefreshDefinitionList();
            int index = m_Definitions.IndexOf(definition);
            if (index >= 0)
            {
                m_DefinitionIndex = index;
                m_Adapter.LoadDefinition(definition);
            }
        }
        
        // QWEN : 핵심 알고리즘 작성
        private void DrawBasicInfoTab()
        {
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.SurvivorName)));
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.Description)));
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.PlayerPrefab)));
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.SelectSprite)));
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.SelectAnimController)));
        }
        // QWEN : 핵심 알고리즘 작성
        private void DrawStatsTab()
        {
            EditorGUILayout.LabelField("기본 능력치", EditorStyles.boldLabel);
            foreach (string fieldName in BaseStatFields)
            {
                EditorGUILayout.PropertyField(m_Adapter.FindProperty(fieldName));
            }
            EditorGUILayout.LabelField("레벨당 성장치", EditorStyles.boldLabel);
            foreach (string fieldName in GrowthStatFields)
            {
                EditorGUILayout.PropertyField(m_Adapter.FindProperty(fieldName));
            }
        }
        // QWEN : 핵심 알고리즘 작성
        private void DrawSkillTab()
        {
            EditorGUILayout.LabelField("스킬 정의 할당", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.PrimarySkillDefinition)), new GUIContent("주 기술 (Z)"));
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.SecondarySkillDefinition)), new GUIContent("보조 기술 (X)"));
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.UtilitySkillDefinition)), new GUIContent("유틸리티 (C)"));
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.UltimateSkillDefinition)), new GUIContent("궁극기 (V)"));
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.StrengthenedUltimateSkillDefinition)), new GUIContent("강화 궁극기"));
            EditorGUILayout.HelpBox("강화 궁극기는 증강 획득 시 교체되는 슬롯입니다. 비워두면 강화 궁극기가 없습니다.", MessageType.Info);
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("증강 풀", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.AugmentPool)), true);
            EditorGUILayout.PropertyField(m_Adapter.FindProperty(nameof(SurvivorData.AugmentChoiceCount)));
        }
        // QWEN : 핵심 알고리즘 작성
        private void DrawValidationPanel()
        {
            EditorGUILayout.BeginVertical(GUILayout.Height(k_PanelHeight));
            EditorGUILayout.LabelField("검증 결과", EditorStyles.boldLabel);
            m_PanelScroll = EditorGUILayout.BeginScrollView(m_PanelScroll);
            if (!m_IsValidated)
            {
                EditorGUILayout.HelpBox("검증 실행 전입니다. 상단 '검증 실행' 버튼을 누르세요.", MessageType.Info);
            }
            else if (m_Issues.Count == 0)
            {
                EditorGUILayout.HelpBox("검증 통과: 오류와 경고가 없습니다.", MessageType.Info);
            }
            else
            {
                foreach (ContentIssue issue in m_Issues)
                {
                    MessageType messageType = issue.Level == EIssueLevel.Error ? MessageType.Error : MessageType.Warning;
                    EditorGUILayout.HelpBox($"[{issue.Context}] {issue.Message}", messageType);
                }
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }
        // QWEN : 핵심 알고리즘 작성
        private void CreateNewPlayer()
        {
            string path = EditorUtility.SaveFilePanelInProject("새 플레이어 데이터 생성", "NewSurvivor", "asset", "생성할 위치를 선택하세요.");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }
            SurvivorData data = CreateInstance<SurvivorData>();
            AssetDatabase.CreateAsset(data, path);
            AssetDatabase.SaveAssets();
            RefreshCharacterList();
            int index = m_Characters.IndexOf(data);
            if (index >= 0)
            {
                SelectCharacter(index);
            }
        }
        // QWEN : 핵심 알고리즘 작성
        private void SaveCurrent()
        {
            m_Adapter.Save();
            m_Adapter.SaveDefinition(); 
            m_Adapter.SaveHub();   
            hasUnsavedChanges = false;
            RefreshCharacterList();
        }
        // QWEN : 핵심 알고리즘 작성
        private void SelectCharacter(int index)
        {
            if (index == m_SelectedIndex || index < 0 || index >= m_Characters.Count)
            {
                return;
            }
            if (hasUnsavedChanges)
            {
                int choice = EditorUtility.DisplayDialogComplex("저장되지 않은 변경", "저장하지 않은 변경 사항이 있습니다.", "저장", "취소", "버리기");
                if (choice == 1)
                {
                    return;
                }
                if (choice == 0)
                {
                    SaveCurrent();
                }
            }
            m_SelectedIndex = index;
            m_Adapter.Load(m_Characters[index]);
            m_Adapter.LoadHub(m_Characters[index].PlayerPrefab);
            m_Issues.Clear();
            m_IsValidated = false;
            hasUnsavedChanges = false;
        }
        // QWEN : 핵심 알고리즘 작성
        private void RefreshCharacterList()
        {
            m_Characters.Clear();
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(SurvivorData)}");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                SurvivorData data = AssetDatabase.LoadAssetAtPath<SurvivorData>(path);
                if (data != null)
                {
                    m_Characters.Add(data);
                }
            }
            if (m_SelectedIndex >= m_Characters.Count)
            {
                m_SelectedIndex = -1;
            }
        }
        // QWEN : 핵심 알고리즘 작성
        private void ValidateCurrent()
        {
            m_Issues.Clear();
            SurvivorData data = m_Adapter.Target;
            if (data == null)
            {
                return;
            }
            m_Issues.AddRange(PlayerContentValidator.ValidateSurvivor(data));
            SkillDefinition[] definitions =
            {
                data.PrimarySkillDefinition,
                data.SecondarySkillDefinition,
                data.UtilitySkillDefinition,
                data.UltimateSkillDefinition,
                data.StrengthenedUltimateSkillDefinition
            };
            HashSet<SkillDefinition> checkedSkills = new HashSet<SkillDefinition>();
            foreach (SkillDefinition definition in definitions)
            {
                if (definition != null && checkedSkills.Add(definition))
                {
                    m_Issues.AddRange(PlayerContentValidator.ValidateSkill(definition));
                }
            }
            m_IsValidated = true;
            Repaint();
        }
    }
}
#endif
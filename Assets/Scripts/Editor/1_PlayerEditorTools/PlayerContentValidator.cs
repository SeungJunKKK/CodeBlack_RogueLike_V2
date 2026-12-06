#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using Player.Components;
using Player.Core;
using Player.Skills;

namespace Editor._1_PlayerEditorTools
{
    public enum EIssueLevel
    {
        Error,
        Warning
    }

    public struct ContentIssue
    {
        public EIssueLevel Level;
        public string Context;
        public string Message;
    }

    /// <summary>
    /// 플레이어 콘텐츠 데이터 에셋의 참조 무결성과 필수 수치를 검증합니다.
    /// </summary>
    public static class PlayerContentValidator
    {
        // QWEN : 핵심 알고리즘 작성
        [MenuItem("Tools/CodeBlack/플레이어 콘텐츠 검증")]
        public static void ValidateAll()
        {
            List<ContentIssue> issues = new List<ContentIssue>();
            foreach (SkillDefinition definition in FindAllAssets<SkillDefinition>())
            {
                issues.AddRange(ValidateSkill(definition));
            }
            foreach (SurvivorData data in FindAllAssets<SurvivorData>())
            {
                issues.AddRange(ValidateSurvivor(data));
            }
            LogIssues(issues);
        }
        // QWEN : 핵심 알고리즘 작성
        public static List<ContentIssue> ValidateSkill(SkillDefinition definition)
        {
            List<ContentIssue> issues = new List<ContentIssue>();
            if (definition == null)
            {
                return issues;
            }
            string context = definition.name;
            if (definition.SkillModulePrefab == null)
            {
                issues.Add(Error(context, "스킬 모듈 프리팹이 비어 있습니다."));
            }
            else if (definition.GetModuleTemplate() == null)
            {
                issues.Add(Error(context, "모듈 프리팹에 PlayerSkillModule 컴포넌트가 없습니다."));
            }
            if (definition.ScanType != EScanType.None)
            {
                if (string.IsNullOrEmpty(definition.AnimationName))
                {
                    issues.Add(Warning(context, "애니메이션 이름이 비어 있습니다."));
                }
                if (definition.DamageMultiplier <= 0f)
                {
                    issues.Add(Error(context, $"데미지 배율이 0 이하입니다: {definition.DamageMultiplier}"));
                }
                if (RequiresRange(definition.ScanType) && definition.Range <= 0f)
                {
                    issues.Add(Error(context, $"사거리가 0 이하입니다: {definition.Range}"));
                }
                if (RequiresHitbox(definition.ScanType) && definition.HitboxSize == Vector2.zero)
                {
                    issues.Add(Error(context, "히트박스 크기가 zero입니다."));
                }
                if (definition.ScanType == EScanType.Projectile && definition.ProjectilePrefab == null)
                {
                    issues.Add(Error(context, "투사체 프리팹이 비어 있습니다."));
                }
            }
            if (string.IsNullOrEmpty(definition.SFXAddress))
            {
                issues.Add(Warning(context, "효과음 주소가 비어 있습니다. (허브 폴백 사용 시 정상)"));
            }
            ValidateAddress(issues, context, definition.SFXAddress);
            ValidateAddress(issues, context, definition.BlockSFXAddress);
            ValidateDustPrefab(issues, context, definition.DustPrefab);
            return issues;
        }
        // QWEN : 핵심 알고리즘 작성
        public static List<ContentIssue> ValidateSurvivor(SurvivorData data)
        {
            List<ContentIssue> issues = new List<ContentIssue>();
            if (data == null)
            {
                return issues;
            }
            string context = data.name;
            ValidateSlot(issues, context, "주 기술", data.PrimarySkillDefinition, ESkillType.Primary_Z);
            ValidateSlot(issues, context, "보조 기술", data.SecondarySkillDefinition, ESkillType.Secondary_X);
            ValidateSlot(issues, context, "유틸리티", data.UtilitySkillDefinition, ESkillType.Utility_C);
            ValidateSlot(issues, context, "궁극기", data.UltimateSkillDefinition, ESkillType.Ultimate_V);
            if (data.StrengthenedUltimateSkillDefinition != null &&
                data.StrengthenedUltimateSkillDefinition.SlotType != ESkillType.Ultimate_V)
            {
                issues.Add(Error(context, "강화 궁극기 슬롯이 궁극기 타입과 일치하지 않습니다."));
            }
            List<SkillDefinition> equipped = new List<SkillDefinition>
            {
                data.PrimarySkillDefinition,
                data.SecondarySkillDefinition,
                data.UtilitySkillDefinition,
                data.UltimateSkillDefinition
            };
            HashSet<ESkillType> seenSlots = new HashSet<ESkillType>();
            foreach (SkillDefinition definition in equipped)
            {
                if (definition == null)
                {
                    continue;
                }
                if (!seenSlots.Add(definition.SlotType))
                {
                    issues.Add(Error(context, $"슬롯 중복 장착: {definition.SlotType}"));
                }
            }
            if (data.PlayerPrefab == null)
            {
                issues.Add(Error(context, "플레이어 프리팹이 비어 있습니다."));
            }
            else
            {
                PlayerHub hub = data.PlayerPrefab.GetComponent<PlayerHub>();
                if (hub == null)
                {
                    issues.Add(Error(context, "플레이어 프리팹에 PlayerHub가 없습니다."));
                }
                else
                {
                    ValidateAddress(issues, context, hub.Z_SFXAddress);
                    ValidateAddress(issues, context, hub.X_SFXAddress);
                    ValidateAddress(issues, context, hub.C_SFXAddress);
                    ValidateAddress(issues, context, hub.V_SFXAddress);
                    ValidateAddress(issues, context, hub.VStrengthened_SFXAddress);
                    ValidateAddress(issues, context, hub.Jump_SFXAddress);
                    ValidateAddress(issues, context, hub.Dash_SFXAddress);
                    ValidateAddress(issues, context, hub.DustAddress);
                    ValidateDustPrefab(issues, context, LoadAddressablePrefab(hub.DustAddress));
                    ValidateDustPrefab(issues, context, hub.m_ShieldSlamDustPrefab);
                    ValidateSkillAnimations(issues, data, context);
                }
            }
            return issues;
        }
        // QWEN : 핵심 알고리즘 작성
        private static void ValidateSlot(List<ContentIssue> issues, string context, string slotName,
            SkillDefinition definition, ESkillType expectedSlot)
        {
            if (definition == null)
            {
                issues.Add(Error(context, $"{slotName} 스킬 정의가 비어 있습니다."));
                return;
            }
            if (definition.SlotType != expectedSlot)
            {
                issues.Add(Error(context, $"{slotName} 슬롯 불일치: {definition.SlotType} (기대: {expectedSlot})"));
            }
        }
        // QWEN : 핵심 알고리즘 작성
        private static void ValidateAddress(List<ContentIssue> issues, string context, string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                return;
            }
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                issues.Add(Warning(context, "어드레서블 설정이 없어 주소 검증을 건너뜁니다."));
                return;
            }
            if (settings.FindAssetEntry(address) == null)
            {
                issues.Add(Warning(context, $"어드레서블 주소를 찾을 수 없습니다: {address}"));
            }
        }
        // AI작성: 
        private static void ValidateSkillAnimations(List<ContentIssue> issues, SurvivorData data, string context)
        {
            Animator animator = data.PlayerPrefab.GetComponentInChildren<Animator>();
            if (animator == null || animator.runtimeAnimatorController == null)
            {
                issues.Add(Warning(context, "프리팹에 Animator 또는 컨트롤러가 없습니다."));
                return;
            }
            AnimatorController controller = animator.runtimeAnimatorController as AnimatorController;
            AnimatorOverrideController overrideController = animator.runtimeAnimatorController as AnimatorOverrideController;
            if (controller == null && overrideController != null)
            {
                controller = overrideController.runtimeAnimatorController as AnimatorController;
            }
            if (controller == null)
            {
                return;
            }
            HashSet<string> stateNames = new HashSet<string>();
            foreach (AnimatorControllerLayer layer in controller.layers)
            {
                CollectStateNames(layer.stateMachine, stateNames);
            }
            SkillDefinition[] definitions =
            {
                data.PrimarySkillDefinition,
                data.SecondarySkillDefinition,
                data.UtilitySkillDefinition,
                data.UltimateSkillDefinition,
                data.StrengthenedUltimateSkillDefinition
            };
            foreach (SkillDefinition definition in definitions)
            {
                if (definition == null)
                {
                    continue;
                }
                CheckAnimationName(issues, context, definition, definition.AnimationName, stateNames);
                CheckAnimationName(issues, context, definition, definition.AltAnimationName, stateNames);
            }
        }

        // AI작성
        private static void CollectStateNames(AnimatorStateMachine machine, HashSet<string> stateNames)
        {
            foreach (ChildAnimatorState child in machine.states)
            {
                stateNames.Add(child.state.name);
            }
            foreach (ChildAnimatorStateMachine child in machine.stateMachines)
            {
                CollectStateNames(child.stateMachine, stateNames);
            }
        }

        // AI작성
        private static void CheckAnimationName(List<ContentIssue> issues, string context,
            SkillDefinition definition, string animationName, HashSet<string> stateNames)
        {
            if (string.IsNullOrEmpty(animationName) || stateNames.Contains(animationName))
            {
                return;
            }
            issues.Add(Warning(context, $"{definition.name}: 애니메이터에 '{animationName}' 상태가 없습니다. 애니메이션 이벤트 구동 스킬은 발동하지 않을 수 있습니다."));
        }

        // AI작성
        private static void ValidateDustPrefab(List<ContentIssue> issues, string context, GameObject prefab)
        {
            if (prefab == null)
            {
                return;
            }
            SpriteRenderer spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>();
            Animator animator = prefab.GetComponentInChildren<Animator>();
            if (spriteRenderer != null && animator != null && spriteRenderer.sprite == null)
            {
                issues.Add(Warning(context, $"더스트 프리팹 '{prefab.name}': 스프라이트가 비어 있고 Animator가 있습니다. 기본 상태 스프라이트가 노출될 수 있습니다."));
            }
        }

        // AI작성
        private static GameObject LoadAddressablePrefab(string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                return null;
            }
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                return null;
            }
            AddressableAssetEntry entry = settings.FindAssetEntry(address);
            if (entry == null)
            {
                return null;
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(entry.AssetPath);
        }
        
        // QWEN : 핵심 알고리즘 작성
        private static bool RequiresRange(EScanType scanType)
        {
            switch (scanType)
            {
                case EScanType.LinearSingle:
                case EScanType.LinearMulti:
                case EScanType.BoxDirection:
                case EScanType.CircleOverlap:
                    return true;
                case EScanType.None:
                case EScanType.BoxOverlap:
                case EScanType.Projectile:
                    return false;
                default:
                    throw new NotImplementedException($"unhandled: {scanType}");
            }
        }
        // QWEN : 핵심 알고리즘 작성
        private static bool RequiresHitbox(EScanType scanType)
        {
            switch (scanType)
            {
                case EScanType.BoxDirection:
                case EScanType.BoxOverlap:
                    return true;
                case EScanType.None:
                case EScanType.LinearSingle:
                case EScanType.LinearMulti:
                case EScanType.CircleOverlap:
                case EScanType.Projectile:
                    return false;
                default:
                    throw new NotImplementedException($"unhandled: {scanType}");
            }
        }
        // QWEN : 핵심 알고리즘 작성
        private static List<T> FindAllAssets<T>() where T : UnityEngine.Object
        {
            List<T> assets = new List<T>();
            string[] guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                T asset = AssetDatabase.LoadAssetAtPath<T>(path);
                if (asset != null)
                {
                    assets.Add(asset);
                }
            }
            return assets;
        }
        // QWEN : 핵심 알고리즘 작성
        private static ContentIssue Error(string context, string message)
        {
            return new ContentIssue { Level = EIssueLevel.Error, Context = context, Message = message };
        }
        // QWEN : 핵심 알고리즘 작성
        private static ContentIssue Warning(string context, string message)
        {
            return new ContentIssue { Level = EIssueLevel.Warning, Context = context, Message = message };
        }
        // QWEN : 핵심 알고리즘 작성
        private static void LogIssues(List<ContentIssue> issues)
        {
            int errorCount = 0;
            int warningCount = 0;
            foreach (ContentIssue issue in issues)
            {
                if (issue.Level == EIssueLevel.Error)
                {
                    errorCount++;
                    Debug.LogError($"[콘텐츠 검증] {issue.Context}: {issue.Message}");
                }
                else
                {
                    warningCount++;
                    Debug.LogWarning($"[콘텐츠 검증] {issue.Context}: {issue.Message}");
                }
            }
            Debug.Log($"[콘텐츠 검증] 완료 — 오류 {errorCount}건 / 경고 {warningCount}건");
        }
    }
}
#endif
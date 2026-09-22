using UnityEngine;

public class EnemyDataSO : ScriptableObject
{
    [Header("스탯 (기본값 — 적 배율이 곱해짐)")]
    public float BaseHp = 80f;
    public float BaseDamage = 12f; 

    [Header("전투 / 이동")]
    public float MoveSpeed = 3f;
    public float AttackRange = 1.5f;
    public float AttackCooldown = 2f;

    [Header("보상")]
    public int BaseGold = 2;
    public float BaseExp = 12f;
    public float ExpPerLevel = 3f;

    [Header("사운드 (Addressable 경로)")]
    public string SpawnSoundAddress = "";
    public string AttackSoundAddress = "";
    public string HitSoundAddress = "";
    public string DeathSoundAddress = "";
}
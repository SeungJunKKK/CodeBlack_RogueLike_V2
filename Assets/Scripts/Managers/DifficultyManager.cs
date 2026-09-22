using UnityEngine;

public class DifficultyManager : Singleton<DifficultyManager>
{
    [Header("스테이지 보정 (RoR1 enemy_buff)")]
    [Tooltip("스테이지를 하나 넘길 때마다 적 배율에 더해지는 값.  0이면 보정 없음")]
    [SerializeField] private float m_StageBonus = 0f;
    private const float k_BaseCoeff = 1.0f;
    private const float k_LevelDivisor = 0.33f;

    // 계수가 1 오르는 데 걸리는 시간(초)
    private const float k_SecondPerUnit = 180f;

    [SerializeField]
    // 실제 값은 CoreManagers.prefab 에서 설정.
    private float[] m_LevelThresholds = { 2.5f, 4f, 5.5f, 7f, 8.5f, 10f, 11.5f, 13f, 14.5f };

    private float m_ElapsedSeconds;

    public EGameDifficulty SelectedDifficulty { get; private set; } = EGameDifficulty.Rainstorm;
    private float m_DifficultyTimeMultiplier = 1.0f;

    public float Coefficient { get; private set; }
    public EDifficultyLevel Level { get; private set; }

    // 지금까지 넘긴 스테이지 수, 첫 스테이지는 0
    public int StagesPassed { get; private set; }

    // 모든 적의 체력·공격력에 곱하는 배율
    public float EnemyMultiplier => Coefficient      + StagesPassed * m_StageBonus;

    // 기본 스텟에 적 배율을 곱해 반환
    public float ScaleEnemyStat(float baseValue) => baseValue * EnemyMultiplier;


    /// <summary>
    /// 경험치 계산에만 사용. 체력·공격력은 ScaleEnemyStat 을 쓴다.
    /// 최종 스탯 = 기본값 + 레벨당증가분 × (Level - 1)
    /// </summary>
    public int EnemyLevel
    {
        get
        {
            int level = 1 + Mathf.FloorToInt((Coefficient - k_BaseCoeff) / k_LevelDivisor);
            return Mathf.Clamp(level, 1, 99);
        }
    }
    public float ElapsedSeconds => m_ElapsedSeconds;

    protected override void Awake()
    {
        base.Awake();

        if (Instance != null && Instance != this)
        {
            return;
        }

        EventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
        EventBus.Subscribe<StageStartedEvent>(OnStageStarted);
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
        EventBus.Unsubscribe<StageStartedEvent>(OnStageStarted);
    }
    public void SetGameDifficulty(EGameDifficulty difficulty)
    {
        SelectedDifficulty = difficulty;
        switch (difficulty)
        {
            case EGameDifficulty.Drizzle:
                m_DifficultyTimeMultiplier = 0.5f; // 난이도 상승 50% 속도
                break;
            case EGameDifficulty.Rainstorm:
                m_DifficultyTimeMultiplier = 1.0f; // 표준 속도
                break;
            case EGameDifficulty.Monsoon:
                m_DifficultyTimeMultiplier = 1.5f; // 매우 빠른 상승 
                break;
        }
        Debug.Log($"<color=yellow>[DifficultyManager] 난이도가 {difficulty}(으)로 설정됨. 시간 배율: {m_DifficultyTimeMultiplier}</color>");
    }
 
    /// <summary>
    /// 골드 드랍 배율. 몬스터가 사망 이벤트 발행 전에 곱한다.
    /// </summary>
    /// <returns>현재 난이도 계수</returns>
    public float GetGoldMultiplier()
    {
        return 2f * Coefficient;      // RoR2: gold = 2 × coeff × rewardCoefficient
    }

    /// <summary>
    /// 레벨 스케일링이 적용된 스탯값을 반환한다.
    /// </summary>
    /// <param name="baseValue">1레벨 기준 기본값</param>
    /// <param name="perLevel">레벨당 증가량</param>
    public float GetScaledStat(float baseValue, float perLevel)
    {
        return baseValue + perLevel * (EnemyLevel - 1);
    }

    /// <summary>
    /// 시간별 게이지 상승하는 프로그레스바용 값을 반환하는 헬퍼 함수
    /// </summary>
    /// <returns>0~1, 다음 단계까지의 진행도</returns>
    public float GetLevelProgress()
    {
        int index = (int)Level;
        if (index >= m_LevelThresholds.Length)
        {
            return 1f;// 최고 단계
        }
        float prev = index == 0 ? k_BaseCoeff : m_LevelThresholds[index - 1];
        float next = m_LevelThresholds[index];
        return Mathf.Clamp01((Coefficient - prev) / (next - prev));
    }

    /// <summary>
    /// 경과 시간으로 계수를 계산하고, 난이도가 바뀌면 이벤트 발행
    /// </summary>
    private void RefreshDifficulty()
    {
        Coefficient = k_BaseCoeff + (m_ElapsedSeconds / k_SecondPerUnit) * m_DifficultyTimeMultiplier;

        EDifficultyLevel newLevel = CalculateLevel(Coefficient);
        if (newLevel == Level)
        {
            return;
        }

        Level = newLevel;
        EventBus.Publish(new DifficultyChangedEvent { Level = Level, Coefficient = Coefficient });
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    /// <summary>
    /// [치트] 시간을 증가시킴.
    /// </summary>
    public void AddDebugTime(float seconds)
    {
        m_ElapsedSeconds += seconds;
        RefreshDifficulty();
    }
#endif

    private void Update()
    {
        if (GameManager.Instance.State != EGameState.Playing)
        {
            return;
        }
        m_ElapsedSeconds += Time.deltaTime;
        RefreshDifficulty();
    }

    private EDifficultyLevel CalculateLevel(float coeff)
    {
        int index = 0;

        for (int i = 0; i < m_LevelThresholds.Length; ++i)
        {
            if (coeff >= m_LevelThresholds[i])
            {
                ++index;
            }
            else
            {
                break;
            }
        }

        return (EDifficultyLevel)index;
    }

    private void OnGameStateChanged(GameStateChangedEvent e)
    {
        // 새 게임 시작했을 때만 리셋
        if (e.Current == EGameState.Playing && e.Previous == EGameState.Ready)
        {
            m_ElapsedSeconds = 0;
            Coefficient = k_BaseCoeff;
            Level = EDifficultyLevel.VeryEasy;
            StagesPassed = 0;
        }
    }

    private void OnStageStarted(StageStartedEvent e)
    {
        StagesPassed++;
    }
}

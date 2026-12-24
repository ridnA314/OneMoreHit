using System;
using UnityEngine;

// 한 회차의 흐름. 파밍 시간이 다 되거나 마왕을 부르면 마왕전으로 넘어가고, 마왕전의 결과로 게임이 끝난다
public class GameFlowManager : SingletonBehaviour<GameFlowManager>
{
    // 제한 시간(초). 서버의 기획 데이터가 있으면 그 값으로 바뀐다
    [SerializeField] private float _farmingTimeLimit = 600f;
    [SerializeField] private float _bossTimeLimit = 180f;

    public GameState CurrentState { get; private set; } = GameState.Ready;

    // 계정의 누적 플레이 시간(초). 오래 쌓여도 프레임 시간이 버려지지 않도록 double로 센다
    public double GameTimer { get; private set; }

    // 이번 회차에 파밍한 시간(초). 제한 시간에서 멈추고, 마왕을 부르면 곧바로 제한 시간이 된다
    public double FarmingTimer { get; private set; }

    // 마왕전을 진행한 시간(초)
    public double BossTimer { get; private set; }

    public bool IsPlaying => Instance != null && CurrentState == GameState.Playing;
    public bool IsBossBattle { get; private set; }

    // 파밍 제한 시간에 다가간 비율(0~1)
    public float FarmingProgress => Mathf.Clamp01((float)(FarmingTimer / _farmingTimeLimit));
    public double FarmingTimeLeft => Math.Max(0, _farmingTimeLimit - FarmingTimer);
    public double BossTimeLeft => Math.Max(0, _bossTimeLimit - BossTimer);
    public double ClearTime => FarmingTimer + BossTimer;

    public event Action<GameState, GameState> StateChanged;

    protected override void Awake()
    {
        base.Awake();

        GameData gameData = PlayerDataManager.GameData;
        if (gameData != null && gameData.HasBoss)
        {
            _farmingTimeLimit = gameData.FarmingTimeLimit;
            _bossTimeLimit = gameData.BossTimeLimit;
        }

        _farmingTimeLimit += SkillManager.GetValue(SkillType.FarmingTime);

        PlayerProgress progress = PlayerDataManager.Progress;
        if (progress == null) return;

        GameTimer = progress.PlayTime;
        FarmingTimer = progress.RunTime;
    }

    private void Start()
    {
        // 처음 들어온 계정은 조작 안내에서 확인을 눌러야 시작한다
        if (!PlayerDataManager.NeedsGuide) StartGame();
    }

    private void Update()
    {
        if (!IsPlaying) return;

        GameTimer += Time.deltaTime;
        if (IsBossBattle)
        {
            BossTimer += Time.deltaTime;
            if (BossTimeLeft <= 0) GameOver();
            return;
        }

        FarmingTimer += Time.deltaTime;
        if (FarmingTimer < _farmingTimeLimit) return;

        FarmingTimer = _farmingTimeLimit;
        ChangeState(GameState.BossIntro);
    }

    private void OnDestroy()
    {
        // 게임 오버나 일시 정지로 멈춘 시간을 다음 씬으로 넘기지 않는다
        Time.timeScale = 1f;
    }

    public void WriteTo(PlayerProgress progress)
    {
        progress.PlayTime = GameTimer;
        progress.RunTime = FarmingTimer;
    }

    private void ChangeState(GameState nextState)
    {
        if (CurrentState == nextState) return;

        GameState previousState = CurrentState;
        CurrentState = nextState;
        StateChanged?.Invoke(previousState, nextState);
    }

    public void StartGame()
    {
        ChangeState(GameState.Playing);
    }

    // 강화나 도감 화면은 뒤쪽 필드가 계속 움직이도록 상태만 바꾸고, 일시 정지 화면은 시간까지 멈춘다
    public void Pause(bool stopTime = false)
    {
        if (CurrentState != GameState.Playing) return;

        if (stopTime) Time.timeScale = 0f;
        ChangeState(GameState.Paused);
    }

    public void Resume()
    {
        if (CurrentState != GameState.Paused) return;

        Time.timeScale = 1f;
        ChangeState(GameState.Playing);
    }

    // 남은 파밍을 건너뛰고 마왕을 부른다. 건너뛴 시간은 누적 플레이 시간에 더하지 않는다
    public void CallBoss()
    {
        if (!IsPlaying || IsBossBattle) return;

        FarmingTimer = _farmingTimeLimit;
        ChangeState(GameState.BossCall);
    }

    // 마왕을 부르는 연출이 끝나면 부른다
    public void StartBossIntro()
    {
        if (CurrentState != GameState.BossCall) return;

        ChangeState(GameState.BossIntro);
    }

    // 암전된 동안 필드와 함께 바꾼다. 시간은 StartBossBattle부터 흐른다
    public void EnterBossBattle()
    {
        if (CurrentState != GameState.BossIntro) return;

        IsBossBattle = true;
    }

    public void StartBossBattle()
    {
        if (CurrentState != GameState.BossIntro) return;

        ChangeState(GameState.Playing);
    }

    // 결과 화면이 떠 있는 동안 게임을 멈춘다
    public void GameOver()
    {
        if (!IsPlaying) return;

        Time.timeScale = 0f;

        // 결과 화면이 받은 포인트를 보여 주므로 상태를 바꾸기 전에 정산한다
        if (RebirthManager.Instance != null) RebirthManager.Instance.Settle();
        EndGame(GameState.GameOver);
    }

    public void GameClear()
    {
        if (!IsPlaying) return;

        EndGame(GameState.GameClear);
    }

    public static bool TryGetPlayTime(out double time)
    {
        time = 0;
        if (Instance == null) return false;

        time = Instance.GameTimer;
        return true;
    }

    private void EndGame(GameState result)
    {
        ChangeState(result);
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.Save();
    }
}

using System;
using TMPro;
using UnityEngine;

public class GameFlowManager : SingletonBehaviour<GameFlowManager>
{
    public GameState CurrentState { get; private set; } = GameState.Ready;

    // 계정의 누적 플레이 시간(초). 오래 쌓여도 프레임 시간이 버려지지 않도록 double로 센다
    public double GameTimer { get; private set; }

    public bool IsPlaying => Instance != null && CurrentState == GameState.Playing;

    public event Action<GameState, GameState> StateChanged;

    protected override void Awake()
    {
        base.Awake();
        if (PlayerDataManager.Progress != null) GameTimer = PlayerDataManager.Progress.PlayTime;
    }

    private void Start()
    {
        //TEST
        StartGame();
    }

    private void Update()
    {
        if (IsPlaying)
        {
            GameTimer += Time.deltaTime;
        }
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

    public void Pause()
    {
        ChangeState(GameState.Paused);
    }

    public void Resume()
    {
        if (CurrentState != GameState.Paused) return;

        ChangeState(GameState.Playing);
    }

    public void GameOver()
    {
        ChangeState(GameState.GameOver);
    }

    public static bool TryGetPlayTime(out double time)
    {
        time = 0;
        if (Instance == null) return false;

        time = Instance.GameTimer;
        return true;
    }
}
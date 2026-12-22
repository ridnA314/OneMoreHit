using System;
using TMPro;
using UnityEngine;

public class GameFlowManager : SingletonBehaviour<GameFlowManager>
{
    public GameState CurrentState { get; private set; } = GameState.Ready;
    public float GameTimer { get; private set; } = 0f;

    public bool IsPlaying => Instance != null && CurrentState == GameState.Playing;

    public event Action<GameState, GameState> StateChanged;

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

    public static bool TryGetPlayTime(out float time)
    {
        time = 0f;
        if (Instance == null) return false;

        time = Instance.GameTimer;
        return true;
    }
}
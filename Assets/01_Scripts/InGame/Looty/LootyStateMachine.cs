using System;
using UnityEngine;

public class LootyStateMachine : MonoBehaviour
{
    public StateType CurrentState { get; private set; } = StateType.Idle;

    public bool IsCasting => CurrentState == StateType.Casting;
    public bool IsMoving => CurrentState == StateType.Moving;
    public bool IsInteracting => CurrentState == StateType.Interacting;
    public bool IsDead => CurrentState == StateType.Dead;
    public bool IsStunned => CurrentState == StateType.Stunned;
    public bool CanInteract => !IsDead && !IsInteracting && !IsStunned && !IsCasting;
    public bool CanMove => !IsDead && !IsStunned &&
                           (CurrentState is StateType.Idle or StateType.Attacking or StateType.Moving);

    public event Action<StateType, StateType> StateChanged; //Next State가 Dead라면 GameFlow 및 UI 처리

    public bool TryChangeState(StateType nextState)
    {
        if (CurrentState == nextState) return false;
        if (!CanTransition(CurrentState, nextState)) return false;

        StateType previousState = CurrentState;
        CurrentState = nextState;
        StateChanged?.Invoke(previousState, nextState);

        return true;
    }

    private bool CanTransition(StateType current, StateType next)
    {
        if (current == StateType.Dead) return false;
        if (current == StateType.Stunned) return false;
        if (next == StateType.Dead) return true;
        if (next == StateType.Stunned) return true;
        if (next == StateType.Idle) return true;

        // Moving 상태에서 공격이나 스킬 시전으로 전환을 허용
        if (current == StateType.Moving && (next == StateType.Attacking || next == StateType.Casting))
            return true;
        // 공격 모션 중에도 스킬 시전으로 전환을 허용 -> 스킬 시전 시 진행중인 모션 해제
        if (current == StateType.Attacking && next == StateType.Casting)
            return true;

        return current == StateType.Idle;
    }
}

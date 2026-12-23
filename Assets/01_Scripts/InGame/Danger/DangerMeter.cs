using UnityEngine;

// 파밍 시간이 제한 시간에 얼마나 다가갔는지를 위험 단계로 바꾼다. 위험 연출은 모두 이 값을 따른다
public class DangerMeter : MonoBehaviour
{
    // 제한 시간에 대한 비율
    [SerializeField, Range(0f, 1f)] private float _omenRatio = 0.7f;
    [SerializeField, Range(0f, 1f)] private float _imminentRatio = 0.9f;

    public DangerPhase Phase
    {
        get
        {
            float progress = GetFarmingProgress();
            if (progress < _omenRatio) return DangerPhase.Peaceful;

            return progress < _imminentRatio ? DangerPhase.Omen : DangerPhase.Imminent;
        }
    }

    // 마지막 단계가 진행된 비율(0~1). 배경음악을 넣으면 불길한 음악으로 섞는 비율도 이 값을 쓴다
    public float ImminentProgress => Mathf.InverseLerp(_imminentRatio, 1f, GetFarmingProgress());

    private static float GetFarmingProgress()
    {
        return GameFlowManager.Instance == null ? 0f : GameFlowManager.Instance.FarmingProgress;
    }
}

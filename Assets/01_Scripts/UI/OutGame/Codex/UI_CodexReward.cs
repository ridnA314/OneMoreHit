using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 도감 보상 하나의 조건과 스킬 포인트, 수령 상태
public class UI_CodexReward : MonoBehaviour
{
    [Serializable]
    private struct StateStyle
    {
        public CodexRewardState State;
        public Sprite Frame;
        public Color TextColor;
    }

    [SerializeField] private Image _frame;
    [SerializeField] private TextMeshProUGUI _conditionText;
    [SerializeField] private TextMeshProUGUI _pointText;
    [SerializeField] private StateStyle[] _styles;

    public void Show(CodexReward reward, CodexRewardState state)
    {
        _conditionText.text = reward.IsFirst ? "최초" : $"{reward.RequiredCount}개";
        _pointText.text = state == CodexRewardState.Claimed ? "완료" : $"+{reward.SkillPoint}";

        StateStyle style = Array.Find(_styles, candidate => candidate.State == state);
        _frame.sprite = style.Frame;
        _conditionText.color = style.TextColor;
        _pointText.color = style.TextColor;
    }
}

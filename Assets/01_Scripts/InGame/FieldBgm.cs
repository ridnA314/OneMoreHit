using UnityEngine;

// 필드의 배경음악. 마왕이 다가올수록 불길한 음악으로 섞다가 전투가 시작되면 마왕전 음악으로 바꾸고, 게임이 끝나면 결과 화면의 소리만 남긴다
public class FieldBgm : MonoBehaviour
{
    [SerializeField] private DangerMeter _dangerMeter;

    private void Update()
    {
        GameFlowManager gameFlow = GameFlowManager.Instance;
        switch (gameFlow.CurrentState)
        {
            case GameState.GameOver:
            case GameState.GameClear:
                BgmManager.Stop();
                break;
            case GameState.Playing or GameState.Paused when gameFlow.IsBossBattle:
                BgmManager.Play(BgmType.Mawang);
                break;
            default:
                BgmManager.Blend(BgmType.Main, BgmType.Omen, _dangerMeter.ImminentProgress);
                break;
        }
    }
}

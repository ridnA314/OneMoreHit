using UnityEngine;

// 씬에 들어오면 정해진 배경음악을 튼다. 상황에 따라 곡이 바뀌는 GameScene은 FieldBgm이 맡는다
public class SceneBgm : MonoBehaviour
{
    [SerializeField] private BgmType _bgm;

    private void Start()
    {
        BgmManager.Play(_bgm);
    }
}

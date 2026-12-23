using System.Collections;
using UnityEngine;

// 파밍 시간이 다 되면 화면을 어둡게 하고, 그동안 필드를 마왕전으로 바꾼 뒤 전투를 시작시킨다
public class BossBattleDirector : MonoBehaviour
{
    [SerializeField] private UI_BossIntro _intro;
    [SerializeField] private Looty _looty;
    [SerializeField] private Vector2 _lootyStartPosition = new Vector2(3.5f, 0f);

    // 마왕전에서 사라지는 것(마몽, 보따리와 아이템 생성, HUD, 게이지, 메뉴)
    [SerializeField] private GameObject[] _farmingObjects;

    // 마왕전에서 나타나는 것(마왕, 체력 UI)
    [SerializeField] private GameObject[] _battleObjects;

    private void Start()
    {
        GameFlowManager.Instance.StateChanged += OnStateChanged;
        SetActive(_battleObjects, false);
    }

    private void OnDestroy()
    {
        if (GameFlowManager.Instance != null) GameFlowManager.Instance.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState previous, GameState next)
    {
        if (next == GameState.BossIntro) StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        yield return _intro.Darken();
        SwitchToBattle();
        yield return _intro.ShowMessage();
        yield return _intro.Brighten();
        GameFlowManager.Instance.StartBossBattle();
    }

    private void SwitchToBattle()
    {
        // 생성을 기다리던 보따리와 아이템도 함께 멈춘다
        SetActive(_farmingObjects, false);
        DestroyAll<Bundle>();
        DestroyAll<Item>();

        GameFlowManager.Instance.EnterBossBattle();
        _looty.EnterBattle(_lootyStartPosition);
        SetActive(_battleObjects, true);
    }

    private static void SetActive(GameObject[] targets, bool isActive)
    {
        foreach (GameObject target in targets)
        {
            target.SetActive(isActive);
        }
    }

    private static void DestroyAll<T>() where T : MonoBehaviour
    {
        foreach (T target in FindObjectsByType<T>(FindObjectsSortMode.None))
        {
            Destroy(target.gameObject);
        }
    }
}

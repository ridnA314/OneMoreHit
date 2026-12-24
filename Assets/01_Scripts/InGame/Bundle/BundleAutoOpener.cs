using System.Collections;
using UnityEngine;

// 자동 개봉 스킬을 배우면 필드에 놓인 보따리를 잠시 뒤 저절로 연다
public class BundleAutoOpener : MonoBehaviour
{
    [SerializeField] private BundleSpawner _bundleSpawner;

    // 떨어지는 연출을 볼 수 있을 만큼 기다린다
    [SerializeField] private float _delay = 1f;

    private void OnEnable()
    {
        _bundleSpawner.Spawned += Register;
    }

    private void OnDisable()
    {
        _bundleSpawner.Spawned -= Register;
    }

    private void Register(Bundle bundle)
    {
        if (SkillManager.IsLearned(SkillType.AutoOpen)) StartCoroutine(OpenAfterDelay(bundle));
    }

    private IEnumerator OpenAfterDelay(Bundle bundle)
    {
        int useCount = bundle.UseCount;
        yield return new WaitForSeconds(_delay);

        // 강화나 도감 화면을 연 동안에는 기다린다
        yield return new WaitUntil(() => GameFlowManager.Instance.IsPlaying);

        // 그사이 직접 열었으면 이미 사라졌거나 다른 보따리로 다시 나왔을 수 있다
        if (bundle != null && bundle.UseCount == useCount) bundle.Open();
    }
}

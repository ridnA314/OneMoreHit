using System;
using System.Collections;
using UnityEngine;

// 마몽의 눈물 게이지가 가득 차면 필드의 무작위 위치에 보따리를 생성한다
public class BundleSpawner : MonoBehaviour
{
    [SerializeField] private Mamong _mamong;
    [SerializeField] private Bundle _bundlePrefab;
    [SerializeField] private BundleDropTableSO _localDropTable;
    [SerializeField] private BundleSpriteTableSO _spriteTable;

    // 울음이 터지는 시점과 맞춘다
    [SerializeField] private float _spawnDelay = 0.4f;

    // HUD에 가리지 않는 필드 영역(월드 좌표)
    [SerializeField] private Rect _spawnArea = new Rect(-6.3f, -3.2f, 11.1f, 5.6f);

    // 캐릭터나 다른 보따리와 띄울 거리
    [SerializeField] private float _clearance = 0.7f;

    private const int MaxPositionTries = 20;

    private IBundleDropTable _dropTable;
    private PrefabPool<Bundle> _bundles;

    public Rect SpawnArea => _spawnArea;

    public event Action<Bundle> Spawned;

    private void Awake()
    {
        _dropTable ??= PlayerDataManager.GameData ?? (IBundleDropTable)_localDropTable;
        _bundles = new PrefabPool<Bundle>(_bundlePrefab);
    }

    private void OnEnable()
    {
        _mamong.OnMaxTear += SpawnAfterDelay;
    }

    private void OnDisable()
    {
        _mamong.OnMaxTear -= SpawnAfterDelay;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(_spawnArea.center, _spawnArea.size);
    }

    // 플레이 중에 테이블을 교체할 때 쓴다
    public void SetDropTable(IBundleDropTable dropTable)
    {
        if (dropTable == null) return;

        _dropTable = dropTable;
    }

    private void SpawnAfterDelay()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(_spawnDelay);

        int count = 1 + Mathf.RoundToInt(UpgradeManager.GetBonus(UpgradeEffect.BundleCount));
        for (int i = 0; i < count; i++)
        {
            Spawn();
        }
    }

    private void Spawn()
    {
        if (!BundleGradePicker.TryPick(BundleDropRateBooster.Apply(_dropTable.DropRates), out BundleGrade grade))
        {
            Debug.LogWarning("BundleSpawner: 드랍 테이블에 뽑을 수 있는 등급이 없습니다.");
            return;
        }

        if (!_spriteTable.TryGetSprite(grade, out Sprite sprite))
        {
            Debug.LogWarning($"BundleSpawner: {grade} 등급의 스프라이트가 없습니다.");
        }

        Bundle bundle = _bundles.Get(GetSpawnPosition());
        bundle.Initialize(grade, sprite, Roll(SkillType.GlitchBundle), Roll(SkillType.HolyBundle));
        if (bundle.IsGlitch) bundle.Opened += SpawnExtra;
        Spawned?.Invoke(bundle);
    }

    // 추가로 나온 보따리도 같은 확률로 글리치가 될 수 있다
    private void SpawnExtra(Bundle bundle)
    {
        Spawn();
    }

    private static bool Roll(SkillType type)
    {
        return UnityEngine.Random.value < SkillManager.GetValue(type);
    }

    private Vector2 GetSpawnPosition()
    {
        Vector2 position = _spawnArea.center;
        for (int i = 0; i < MaxPositionTries; i++)
        {
            position = new Vector2(
                UnityEngine.Random.Range(_spawnArea.xMin, _spawnArea.xMax),
                UnityEngine.Random.Range(_spawnArea.yMin, _spawnArea.yMax));

            if (Physics2D.OverlapCircle(position, _clearance) == null) break;
        }

        // 빈자리가 없으면 마지막 후보에 겹쳐 놓는다
        return position;
    }
}

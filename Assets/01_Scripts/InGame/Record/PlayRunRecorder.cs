using UnityEngine;

// 이번 회차의 플레이를 PlayLogManager의 기록에 적는다. 저장은 PlayerDataManager가 진행도와 함께 한다
public class PlayRunRecorder : MonoBehaviour
{
    [SerializeField] private BundleSpawner _bundleSpawner;
    [SerializeField] private ItemSpawner _itemSpawner;
    [SerializeField] private Mawang _mawang;
    [SerializeField] private Looty _looty;

    // 누적값을 적는 간격. 파밍 시간(초)으로 센다
    [SerializeField] private float _sampleInterval = 10f;

    private void Start()
    {
        _bundleSpawner.Spawned += OnBundleSpawned;
        _itemSpawner.Spawned += OnItemSpawned;
        UpgradeManager.Instance.Purchased += OnPurchased;
        PlayRecordManager.Instance.Clicked += OnClicked;
        GameFlowManager.Instance.StateChanged += OnStateChanged;

        // 시간이 흐르기 전에 만들어 회차의 처음부터 적은 기록임을 남긴다
        TryGetRun(out _);
    }

    private void OnDestroy()
    {
        if (_bundleSpawner != null) _bundleSpawner.Spawned -= OnBundleSpawned;
        if (_itemSpawner != null) _itemSpawner.Spawned -= OnItemSpawned;
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.Purchased -= OnPurchased;
        if (PlayRecordManager.Instance != null) PlayRecordManager.Instance.Clicked -= OnClicked;
        if (GameFlowManager.Instance != null) GameFlowManager.Instance.StateChanged -= OnStateChanged;
    }

    private void Update()
    {
        if (!GameFlowManager.Instance.IsPlaying || !TryGetRun(out PlayRun run)) return;

        if (GameFlowManager.Instance.IsBossBattle)
        {
            WriteBattle(run);
            return;
        }

        run.FarmingTime = GameFlowManager.Instance.FarmingTimer;
        double lastTime = run.Timeline.Count == 0 ? run.RecordedFrom : run.Timeline[run.Timeline.Count - 1].Time;
        if (GetSampleIndex(run.FarmingTime) > GetSampleIndex(lastTime)) AddSample(run);
    }

    // 적지 않을 때는 false. 플레이하는 중에 동의하거나 철회해도 바로 따르도록 적을 때마다 확인한다
    private static bool TryGetRun(out PlayRun run)
    {
        run = null;
        PlayLogManager manager = PlayLogManager.Instance;
        if (manager == null || !manager.IsAgreed) return false;

        int runCount = PlayRecordManager.Instance.RunCount;
        if (manager.Run == null || manager.Run.RunCount != runCount) manager.StartRun(CreateRun(runCount));

        // 클리어한 뒤 다시 로그인해 마왕전을 또 해도 처음의 결과를 남긴다
        run = manager.Run;
        return run.Result == PlayRunResult.Playing;
    }

    private static PlayRun CreateRun(int runCount)
    {
        return new PlayRun
        {
            RunCount = runCount,
            AppVersion = Application.version,
            RecordedFrom = GameFlowManager.Instance.FarmingTimer,
            FarmingTime = GameFlowManager.Instance.FarmingTimer,
            Skills = SkillManager.Instance.GetRecords(),
        };
    }

    private void OnBundleSpawned(Bundle bundle)
    {
        bundle.Opened += OnBundleOpened;
        if (TryGetRun(out PlayRun run)) run.SpawnedBundles++;
    }

    private void OnBundleOpened(Bundle bundle)
    {
        if (TryGetRun(out PlayRun run)) run.OpenedBundles++;
    }

    private void OnItemSpawned(Item item)
    {
        item.Sold += OnItemSold;
    }

    private void OnItemSold(Item item)
    {
        if (!TryGetRun(out PlayRun run)) return;

        run.SoldItems++;
        run.EarnedGold += item.Data.Price;
    }

    private void OnClicked()
    {
        if (TryGetRun(out PlayRun run)) run.Clicks++;
    }

    private void OnPurchased(UpgradeSpec spec)
    {
        if (!TryGetRun(out PlayRun run)) return;

        run.Purchases.Add(new UpgradePurchase
        {
            Type = spec.Type,
            Stage = spec.Stage,
            Level = spec.Level,
            Cost = spec.Cost,
            Time = GameFlowManager.Instance.FarmingTimer,
        });
    }

    private void OnStateChanged(GameState previous, GameState next)
    {
        if (!TryGetRun(out PlayRun run)) return;

        switch (next)
        {
            case GameState.BossCall:
                // 파밍 시간은 이미 제한 시간으로 건너뛰었으므로, 마지막으로 적은 시간으로 부른 시점을 남긴다
                AddSample(run);
                break;
            case GameState.BossIntro:
                run.FarmingTime = GameFlowManager.Instance.FarmingTimer;
                AddSample(run);
                break;
            case GameState.Playing when previous == GameState.BossIntro:
                run.BossTries++;
                break;
            case GameState.GameOver:
                WriteBattle(run);
                run.Result = PlayRunResult.GameOver;
                break;
            case GameState.GameClear:
                WriteBattle(run);
                run.Result = PlayRunResult.GameClear;
                break;
        }
    }

    // 도중에 꺼도 어디까지 싸웠는지 남도록 전투 내내 적는다
    private void WriteBattle(PlayRun run)
    {
        run.BossTime = GameFlowManager.Instance.BossTimer;
        run.BossHealth = _mawang.CurrentHealth;
        run.BossMaxHealth = _mawang.MaxHealth;
        run.LootyHealth = _looty.CurrentHealth;
        run.LootyMaxHealth = _looty.MaxHealth;
    }

    private int GetSampleIndex(double time)
    {
        return (int)(time / _sampleInterval);
    }

    private static void AddSample(PlayRun run)
    {
        // 파밍이 끝난 회차에 다시 로그인하면 같은 시점을 또 적게 된다
        if (run.Timeline.Count > 0 && run.Timeline[run.Timeline.Count - 1].Time >= run.FarmingTime) return;

        run.Timeline.Add(new PlayRunSample
        {
            Time = run.FarmingTime,
            EarnedGold = run.EarnedGold,
            Clicks = run.Clicks,
            OpenedBundles = run.OpenedBundles,
            SoldItems = run.SoldItems,
        });
    }
}

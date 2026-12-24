using System.Threading.Tasks;
using UnityEngine;

// 로그인하면 기획 데이터와 진행도를 서버에서 받아 씬이 바뀌어도 들고 있고, 진행도를 다시 서버에 저장한다.
// 각 매니저는 Awake에서 여기 있는 값을 가져가고, 저장할 때는 여기서 매니저들의 값을 모은다
[DefaultExecutionOrder(-150)]
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    [SerializeField] private float _saveInterval = 30f;

    // 서버가 답하지 않아도 이 시간이 지나면 종료한다
    private const int QuitTimeoutMilliseconds = 3000;

    private GameData _gameData;
    private PlayerProgress _progress;
    private string _playerId;

    private Task _saveTask;
    private bool _isSaveRequested;
    private float _nextSaveTime;

    private bool _isQuitting;
    private bool _canQuit;

    // 로그인하지 않고 GameScene을 바로 재생하면 둘 다 null이고, 각 매니저는 로컬 값을 쓴다
    public static GameData GameData => Instance == null ? null : Instance._gameData;
    public static PlayerProgress Progress => Instance == null ? null : Instance._progress;

    // 게임에 처음 들어온 계정인지. 로그인하지 않았으면 저장할 곳이 없으므로 묻지 않는다
    public static bool NeedsGuide => Progress != null && !Progress.IsGuideSeen;

    private void OnEnable()
    {
        Application.wantsToQuit += OnWantsToQuit;
    }

    private void OnDisable()
    {
        Application.wantsToQuit -= OnWantsToQuit;
    }

    private void Update()
    {
        if (_progress == null || Time.unscaledTime < _nextSaveTime) return;

        Save();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused) Save();
    }

    // 하나라도 받지 못하면 false. 빈 진행도로 시작해 저장된 값을 덮어쓰는 일이 없게 한다
    public async Task<bool> Load(string playerId)
    {
        Clear();

        ServerResponse<GameData> gameData = await ServerClient.Instance.Send<GameData>("GET", "/game-data");
        if (!gameData.IsSuccess) return false;

        ServerResponse<PlayerProgress> progress =
            await ServerClient.Instance.Send<PlayerProgress>("GET", GetProgressPath(playerId));
        if (!progress.IsSuccess) return false;

        _playerId = playerId;
        _gameData = gameData.Body;
        _progress = progress.Body;
        _nextSaveTime = Time.unscaledTime + _saveInterval;
        return true;
    }

    public void Clear()
    {
        _playerId = null;
        _gameData = null;
        _progress = null;
    }

    public void ConfirmGuide()
    {
        if (_progress == null) return;

        _progress.IsGuideSeen = true;
        Save();
    }

    // 저장 중에 다시 부르면 지금 저장이 끝난 뒤 최신 값으로 한 번 더 저장한다
    public Task Save()
    {
        if (_progress == null) return Task.CompletedTask;

        // 저장을 기다리는 사이 씬이 바뀌어 매니저가 사라져도 값을 잃지 않게 지금 모은다
        Capture();
        _isSaveRequested = true;
        _nextSaveTime = Time.unscaledTime + _saveInterval;
        if (_saveTask == null || _saveTask.IsCompleted) _saveTask = SaveRoutine();

        return _saveTask;
    }

    private async Task SaveRoutine()
    {
        while (_isSaveRequested && _progress != null)
        {
            _isSaveRequested = false;

            // 실패하면 다음 저장 때 최신 값으로 다시 보낸다
            await ServerClient.Instance.Send<PlayerProgress>("PUT", GetProgressPath(_playerId), _progress);
            if (PlayLogManager.Instance != null) await PlayLogManager.Instance.Save();
        }
    }

    private void Capture()
    {
        if (CurrencyManager.Instance != null) CurrencyManager.Instance.WriteTo(_progress);
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.WriteTo(_progress);
        if (CodexManager.Instance != null) CodexManager.Instance.WriteTo(_progress);
        if (PlayRecordManager.Instance != null) PlayRecordManager.Instance.WriteTo(_progress);
        if (GameFlowManager.Instance != null) GameFlowManager.Instance.WriteTo(_progress);
        if (SkillManager.Instance != null) SkillManager.Instance.WriteTo(_progress);
        if (RebirthManager.Instance != null) RebirthManager.Instance.WriteTo(_progress);
    }

    private bool OnWantsToQuit()
    {
        if (_canQuit || _progress == null) return true;

        if (!_isQuitting) SaveAndQuit();
        return false;
    }

    private async void SaveAndQuit()
    {
        _isQuitting = true;
        await Task.WhenAny(Save(), Task.Delay(QuitTimeoutMilliseconds));

        _canQuit = true;
        Application.Quit();
    }

    private static string GetProgressPath(string playerId)
    {
        return $"/players/{playerId}/progress";
    }
}

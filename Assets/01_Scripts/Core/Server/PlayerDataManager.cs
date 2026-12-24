using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    // 새로 시작하면 지금 씬의 매니저들은 지워진 값을 들고 있으므로, 씬을 새로 열 때까지 저장하지 않는다
    private bool _isRestarting;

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
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        Application.wantsToQuit -= OnWantsToQuit;
        SceneManager.sceneLoaded -= OnSceneLoaded;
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

    // 진행도를 지우고, 플레이 기록은 서버가 따로 옮겨 둔다. 성공하면 부른 쪽이 씬을 새로 열어야 매니저들이 처음 값을 가져간다.
    // 서버가 지우지 못했으면 false이고, 하던 게임을 이어서 할 수 있다
    public async Task<bool> Restart()
    {
        if (_progress == null || _isRestarting) return false;

        // 보내던 저장이 지운 뒤에 도착하지 않게 한다
        _isRestarting = true;
        if (_saveTask != null) await _saveTask;

        ServerResponse<PlayerProgress> response =
            await ServerClient.Instance.Send<PlayerProgress>("POST", $"/players/{_playerId}/restart");
        if (!response.IsSuccess)
        {
            _isRestarting = false;
            return false;
        }

        _progress = response.Body;
        if (PlayLogManager.Instance != null) PlayLogManager.Instance.ClearRun();
        return true;
    }

    // 저장 중에 다시 부르면 지금 저장이 끝난 뒤 최신 값으로 한 번 더 저장한다
    public Task Save()
    {
        if (_progress == null || _isRestarting) return Task.CompletedTask;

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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _isRestarting = false;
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

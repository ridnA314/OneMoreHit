using System.Threading.Tasks;
using UnityEngine;

// 플레이 기록을 제공할지에 대한 답과 이번 회차의 기록을 들고 있고, 동의한 계정의 기록만 서버에 저장한다.
// 게임에 꼭 필요한 데이터가 아니므로 서버와 주고받지 못해도 게임은 그대로 이어진다
[DefaultExecutionOrder(-150)]
public class PlayLogManager : SingletonBehaviour<PlayLogManager>
{
    // 서버에서 받지 못했으면 null이고, 묻지도 적지도 않는다
    private string _playerId;
    private int _answeredVersion;
    private Task _saveTask;
    private bool _isAnswering;

    public bool IsAvailable => _playerId != null;
    public bool NeedsAnswer => IsAvailable && _answeredVersion < PlayLogConsent.CurrentVersion;
    public bool IsAgreed { get; private set; }

    // 아직 적은 것이 없으면 null
    public PlayRun Run { get; private set; }

    public async Task Load(string playerId)
    {
        Clear();

        ServerResponse<PlayLog> response = await ServerClient.Instance.Send<PlayLog>("GET", GetPath(playerId));
        if (!response.IsSuccess) return;

        PlayLog log = response.Body;
        _playerId = playerId;
        _answeredVersion = log.ConsentVersion;

        // 예전 동의서에 동의했어도 바뀐 동의서에 답하기 전에는 적지 않는다
        IsAgreed = log.IsAgreed && !NeedsAnswer;
        Run = log.Run != null && log.Run.RunCount > 0 ? log.Run : null;
    }

    public void Clear()
    {
        _playerId = null;
        _answeredVersion = 0;
        IsAgreed = false;
        Run = null;
    }

    // 서버에 저장하지 못했으면 false이고, 답은 바뀌지 않는다. 거절하면 서버가 그동안의 기록도 지운다
    public async Task<bool> Answer(bool isAgreed)
    {
        // 보내던 기록이 철회한 뒤에 도착하지 않게 한다
        _isAnswering = true;
        if (_saveTask != null) await _saveTask;

        PlayLogConsent consent = new PlayLogConsent { IsAgreed = isAgreed, Version = PlayLogConsent.CurrentVersion };
        ServerResponse<PlayLogConsent> response =
            await ServerClient.Instance.Send<PlayLogConsent>("PUT", GetPath(_playerId) + "/consent", consent);
        _isAnswering = false;
        if (!response.IsSuccess) return false;

        _answeredVersion = consent.Version;
        IsAgreed = isAgreed;
        if (!isAgreed) Run = null;
        return true;
    }

    public void StartRun(PlayRun run)
    {
        Run = run;
    }

    // 새로 시작하면 회차가 1로 돌아가므로, 예전 1회차의 기록에 이어서 적지 않게 한다
    public void ClearRun()
    {
        Run = null;
    }

    // 실패하면 다음 저장 때 최신 값으로 다시 보낸다
    public Task Save()
    {
        if (!IsAgreed || Run == null || _isAnswering) return Task.CompletedTask;

        _saveTask = ServerClient.Instance.Send<object>("PUT", GetPath(_playerId) + "/run", Run);
        return _saveTask;
    }

    private static string GetPath(string playerId)
    {
        return $"/players/{playerId}/play-log";
    }
}

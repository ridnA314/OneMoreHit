using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// OneMoreHit-Server에 JSON으로 요청을 보낸다. 로그인 토큰을 들고 있다가 요청에 붙이고, 만료되면 새로 받는다.
// 통신 실패도 예외로 던지지 않고 실패한 응답으로 돌려준다
[DefaultExecutionOrder(-200)]
public class ServerClient : SingletonBehaviour<ServerClient>
{
    [Serializable]
    private class ErrorBody
    {
        public string Code;
    }

    [Serializable]
    private class RefreshBody
    {
        public string RefreshToken;
    }

    // 에디터에서는 내 PC에서 켠 서버를, 빌드에서는 배포한 서버를 부른다
    [SerializeField] private string _editorUrl = "http://127.0.0.1:8000";
    [SerializeField] private string _buildUrl;
    [SerializeField] private int _timeoutSeconds = 10;

    private const long Unauthorized = 401;

    private string _baseUrl;
    private string _accessToken;
    private string _refreshToken;

    protected override void Awake()
    {
        base.Awake();

        _baseUrl = (Application.isEditor ? _editorUrl : _buildUrl).TrimEnd('/');
        if (_baseUrl.Length == 0) Debug.LogError("ServerClient: 배포한 서버 주소(_buildUrl)가 비어 있다");
    }

    public void SetTokens(string accessToken, string refreshToken)
    {
        _accessToken = accessToken;
        _refreshToken = refreshToken;
    }

    public void ClearTokens()
    {
        SetTokens(null, null);
    }

    // 응답 본문이 필요 없으면 T를 object로 둔다
    public async Task<ServerResponse<T>> Send<T>(string method, string path, object body = null) where T : class
    {
        (ServerResponse<T> response, long status) = await SendOnce<T>(method, path, body);
        if (status != Unauthorized || string.IsNullOrEmpty(_refreshToken)) return response;
        if (!await TryRefresh()) return response;

        (response, _) = await SendOnce<T>(method, path, body);
        return response;
    }

    private async Task<bool> TryRefresh()
    {
        RefreshBody body = new RefreshBody { RefreshToken = _refreshToken };
        (ServerResponse<ServerSession> response, _) = await SendOnce<ServerSession>("POST", "/auth/refresh", body);
        if (!response.IsSuccess) return false;

        SetTokens(response.Body.AccessToken, response.Body.RefreshToken);
        return true;
    }

    private async Task<(ServerResponse<T> Response, long Status)> SendOnce<T>(string method, string path, object body)
        where T : class
    {
        using UnityWebRequest request = new UnityWebRequest(_baseUrl + path, method);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.timeout = _timeoutSeconds;
        if (!string.IsNullOrEmpty(_accessToken)) request.SetRequestHeader("Authorization", "Bearer " + _accessToken);
        if (body != null)
        {
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(body)));
            request.SetRequestHeader("Content-Type", "application/json");
        }

        try
        {
            await request.SendWebRequest();

            string text = request.downloadHandler.text;
            if (request.result == UnityWebRequest.Result.Success)
            {
                T result = typeof(T) == typeof(object) ? null : JsonUtility.FromJson<T>(text);
                return (ServerResponse<T>.Success(result), request.responseCode);
            }

            Debug.LogWarning($"ServerClient: {method} {path} 실패 ({request.responseCode} {request.error})");
            string code = request.result == UnityWebRequest.Result.ProtocolError
                ? JsonUtility.FromJson<ErrorBody>(text)?.Code
                : null;
            return (ServerResponse<T>.Fail(code), request.responseCode);
        }
        catch (Exception e) when (e is ArgumentException || e is InvalidOperationException)
        {
            // JSON이 아닌 응답이 왔거나, 릴리스 빌드에서 http 주소를 막은 경우
            Debug.LogError($"ServerClient: {method} {path} 실패 ({e.Message})");
            return (ServerResponse<T>.Fail(null), 0);
        }
    }
}

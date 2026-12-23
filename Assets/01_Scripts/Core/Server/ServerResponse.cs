// 서버 요청 하나의 결과. 실패면 Body는 비어 있고 ErrorCode에 이유가 담긴다
public readonly struct ServerResponse<T>
{
    public bool IsSuccess { get; }
    public T Body { get; }

    // 서버에 닿지 못했으면 null
    public string ErrorCode { get; }

    private ServerResponse(bool isSuccess, T body, string errorCode)
    {
        IsSuccess = isSuccess;
        Body = body;
        ErrorCode = errorCode;
    }

    public static ServerResponse<T> Success(T body)
    {
        return new ServerResponse<T>(true, body, null);
    }

    public static ServerResponse<T> Fail(string errorCode)
    {
        return new ServerResponse<T>(false, default, errorCode);
    }
}

namespace ATX.Domain.Common;

public enum AtxErrorKind
{
    Validation,
    NotFound,
    Forbidden,
    Conflict,
    Unauthorized
}

public sealed class AtxException : Exception
{
    public AtxException(AtxErrorKind kind, string code, string message)
        : base(message)
    {
        Kind = kind;
        Code = code;
    }

    public AtxErrorKind Kind { get; }

    public string Code { get; }
}

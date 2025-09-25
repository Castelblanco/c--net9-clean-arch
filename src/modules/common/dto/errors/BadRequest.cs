namespace ServerCleanArch.Src.Modules.Common.Dto.Errors;

public class ErrorBadRequest : ErrorBase
{
    public ErrorBadRequest(string message) : base(message, "bad")
    {
    }
}
namespace ServerCleanArch.Src.Modules.Common.Dto.Errors;

public class ErrorResourceNotFound : ErrorBase
{
    public ErrorResourceNotFound(string message) : base(message, "not_found")
    {
    }
}
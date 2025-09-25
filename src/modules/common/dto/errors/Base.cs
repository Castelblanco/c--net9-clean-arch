using System.Text.Json.Serialization;

namespace ServerCleanArch.Src.Modules.Common.Dto.Errors;

public class ErrorBase : Exception
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = null!;

    public ErrorBase(string message, string code) : base(message)
    {
        this.Code = code;
    }
}
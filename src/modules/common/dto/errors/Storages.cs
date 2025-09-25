namespace ServerCleanArch.Src.Modules.Common.Dto.Errors;

public class ErrorStorages : ErrorBase
{

    public ErrorStorages(Exception exception) : base(exception.Message, "storages_error")
    {

    }
}
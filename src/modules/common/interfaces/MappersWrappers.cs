namespace ServerCleanArch.Src.Modules.Common.Interfaces;

public interface IMappers<TDOM, TAPI>
{
    public TAPI DomToApi(TDOM item);
    public TDOM ApiToDom(TAPI item);
}


public interface IWrappers<TDOM, TDAL>
{
    public TDAL DomToDal(TDOM item);
    public TDOM DalToDom(TDAL item);
}
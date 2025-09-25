using DotNetLib = DotNetEnv.Env;

namespace ServerCleanArch.Src.Infrastructure.Tools;

public class Env
{

    public static string Get(string key)
    {
        return Environment.GetEnvironmentVariable(key) ?? "";
    }

    public static void ReadFileEnv()
    {
        if (!File.Exists(".env"))
        {
            Console.WriteLine(".env File no exist");
            return;
        }

        DotNetLib.Load(".env");
        var env = Get("DOTNET_ENVIRONMENT");
        DotNetLib.Load($".env.{env}");
    }
}
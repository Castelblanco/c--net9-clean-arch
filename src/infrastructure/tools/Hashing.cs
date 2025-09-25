using System.Text;
using Isopoh.Cryptography.Argon2;
using ServerCleanArch.Src.Modules.Common.Interfaces;

namespace ServerCleanArch.Src.Infrastructure.Tools;

public class Hashing : IHashingTool
{
    public string Hash(string txt)
    {
        var config = new Argon2Config
        {
            Type = Argon2Type.DataDependentAddressing,
            Version = Argon2Version.Nineteen,
            TimeCost = 4,
            MemoryCost = 1 << 16,
            Lanes = 4,
            Threads = 4,
            Password = Encoding.UTF8.GetBytes(txt),
            Salt = new byte[16],
        };

        using var argon = new Argon2(config);
        return config.EncodeString(argon.Hash().Buffer);
    }

    public bool Verify(string txt, string hash)
    {
        return Argon2.Verify(hash, txt);
    }
}
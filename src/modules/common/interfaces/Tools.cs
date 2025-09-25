namespace ServerCleanArch.Src.Modules.Common.Interfaces;

public interface IJwtTool
{
    public string GenerateAccess<T>(T payload, string key);
    public string GenerateRefresh<T>(T payload, string key);
    public T Validate<T>(string token, string key);
    public T Decode<T>(string token);
}

public interface IHashingTool
{
    public string Hash(string txt);
    public bool Verify(string txt, string hash);
}

public interface ICryptoTool
{
    public string Encrypt(string txt);
    public string Decrypt(string txt);

    public (string privateKey, string publicKey) CreatePublicAndPrivateKeyPem();
}
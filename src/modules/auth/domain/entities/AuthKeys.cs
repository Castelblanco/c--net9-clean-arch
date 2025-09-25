namespace ServerCleanArch.Src.Modules.Auth.Domain.Entities;

public interface IAuthKeysDOM
{
    public string Id { get; set; }
    public string ResourceId { get; set; }
    public string PublicKey { get; set; }
    public string PrivateKey { get; set; }
}

public class AuthKeysDOM : IAuthKeysDOM
{
    public string Id { get; set; } = null!;
    public string ResourceId { get; set; } = null!;
    public string PublicKey { get; set; } = null!;
    public string PrivateKey { get; set; } = null!;
}

public class AuthKeysFDOM
{
    public string ResourceId { get; set; } = null!;
}
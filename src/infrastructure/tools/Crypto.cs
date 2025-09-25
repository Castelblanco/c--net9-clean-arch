using System.Security.Cryptography;
using System.Text;
using ServerCleanArch.Src.Modules.Common.Interfaces;
using Sodium;

namespace ServerCleanArch.Src.Infrastructure.Tools;

public class Crypto : ICryptoTool
{
    private readonly byte[] _key;
    private const int KeyLength = 32;

    public Crypto()
    {
        var secret = Env.Get("CRYPTO_SECRET");
        if (secret == "") throw new ArgumentNullException("Env CRYPTO_SECRET not exists");
        _key = Convert.FromHexString(secret);
        if (_key.Length != KeyLength)
        {
            throw new ArgumentNullException($"Invalid Env CRYPTO_SECRET, must be length {KeyLength}, is {_key.Length}");
        }
    }

    public string Encrypt(string txt)
    {
        var nonce = SecretBox.GenerateNonce();

        var encrypt = SecretBox.Create(txt, nonce, _key);
        var combined = new byte[nonce.Length + encrypt.Length];
        Buffer.BlockCopy(nonce, 0, combined, 0, nonce.Length);
        Buffer.BlockCopy(encrypt, 0, combined, nonce.Length, encrypt.Length);

        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string txt)
    {
        var combined = Convert.FromBase64String(txt);
        var nonce = new byte[24];
        var encrypt = new byte[combined.Length - nonce.Length];

        Buffer.BlockCopy(combined, 0, nonce, 0, nonce.Length);
        Buffer.BlockCopy(combined, nonce.Length, encrypt, 0, encrypt.Length);
        var plain = SecretBox.Open(encrypt, nonce, _key);
        return Encoding.UTF8.GetString(plain);
    }

    public (string privateKey, string publicKey) CreatePublicAndPrivateKeyPem()
    {
        var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);

        var privateBytes = ecdsa.ExportPkcs8PrivateKey();
        var publicBytes = ecdsa.ExportSubjectPublicKeyInfo();

        return (
            $"-----BEGIN PRIVATE KEY-----\n{TransformBytesToBase64(privateBytes)}\n-----END PRIVATE KEY-----",
            $"-----BEGIN PUBLIC KEY-----\n{TransformBytesToBase64(publicBytes)}\n-----END PUBLIC KEY-----"
        );
    }

    private string TransformBytesToBase64(byte[] bytes)
    {
        return Convert.ToBase64String(bytes, Base64FormattingOptions.InsertLineBreaks);
    }
}
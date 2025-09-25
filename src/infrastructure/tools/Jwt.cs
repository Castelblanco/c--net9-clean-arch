using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Common.Interfaces;

namespace ServerCleanArch.Src.Infrastructure.Tools;

public class Jwt : IJwtTool
{

    private readonly string _payloadKey = "payload";

    private string BuildToken<T>(T payload, string key, int enabledDays)
    {
        var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(key);
        var securityKey = new ECDsaSecurityKey(ecdsa);
        var credentials = new SigningCredentials(
            securityKey, SecurityAlgorithms.EcdsaSha256
        );

        var claims = new[]{
            new Claim(_payloadKey, JsonSerializer.Serialize(payload))
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(enabledDays),
            signingCredentials: credentials
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateAccess<T>(T payload, string key) => BuildToken(payload, key, 1);
    public string GenerateRefresh<T>(T payload, string key) => BuildToken(payload, key, 90);

    public T Validate<T>(string token, string key)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(key);
        try
        {
            var validationParams = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                IssuerSigningKey = new ECDsaSecurityKey(ecdsa),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
            };
            var principal = tokenHandler.ValidateToken(token, validationParams, out SecurityToken validatedToken);
            var claim = principal.FindFirst(_payloadKey);
            if (claim == null) throw new ErrorBadRequest($"Invalid Token, {_payloadKey} not found");
            return JsonSerializer.Deserialize<T>(claim.Value)!;
        }
        catch (SecurityTokenExpiredException)
        {
            throw new ErrorBadRequest("Token Expired");
        }
        catch (Exception)
        {
            throw new ErrorBadRequest("Invalid Token");
        }
    }
    public T Decode<T>(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwToken = tokenHandler.ReadJwtToken(token);

        var claim = jwToken.Claims.FirstOrDefault(c => c.Type == _payloadKey);
        if (claim == null) throw new ErrorBadRequest($"Invalid Token, {_payloadKey} not found");
        return JsonSerializer.Deserialize<T>(claim.Value)!;
    }
}
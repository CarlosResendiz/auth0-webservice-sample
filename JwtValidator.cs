using System;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Security.Claims;
using System.Threading;

public static class JwtValidator
{
    public static ClaimsPrincipal ValidateToken(string token, string domain, string audience)
    {
        var issuer = $"https://{domain}/";

        // Descarga automática de las claves (JWKS)
        var configManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            $"{issuer}.well-known/openid-configuration",
            new OpenIdConnectConfigurationRetriever()
        );

        var config = configManager.GetConfigurationAsync(CancellationToken.None).Result;

        var validationParameters = new TokenValidationParameters
        {
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKeys = config.SigningKeys, // Aquí están las llaves públicas de Auth0
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };

        var handler = new JwtSecurityTokenHandler();
        SecurityToken validatedToken;

        return handler.ValidateToken(token, validationParameters, out validatedToken);
    }
}

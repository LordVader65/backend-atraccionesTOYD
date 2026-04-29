using System.Text;
using System.Text.Json;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Api.Models.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace AtraccionesTuristicas.Backend.LA.Api.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddCustomAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettingsSection = configuration.GetSection("JwtSettings");
        services.Configure<JwtSettings>(jwtSettingsSection);

        var jwtSettings = jwtSettingsSection.Get<JwtSettings>();

        if (jwtSettings is null || string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
        {
            return services;
        }

        var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),

                    RoleClaimType = "role",
                    NameClaimType = "name",

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        // Evita que se escriba el cuerpo por defecto del challenge.
                        context.HandleResponse();

                        if (context.Response.HasStarted)
                        {
                            return;
                        }

                        var details = string.IsNullOrWhiteSpace(context.ErrorDescription)
                            ? Array.Empty<string>()
                            : new[] { context.ErrorDescription! };

                        await WriteApiErrorAsync(
                            context.Response,
                            context.HttpContext.Request.Path,
                            StatusCodes.Status401Unauthorized,
                            "Token ausente o inválido.",
                            details);
                    },
                    OnForbidden = async context =>
                    {
                        if (context.Response.HasStarted)
                        {
                            return;
                        }

                        await WriteApiErrorAsync(
                            context.Response,
                            context.HttpContext.Request.Path,
                            StatusCodes.Status403Forbidden,
                            "El recurso no está permitido para el usuario autenticado.",
                            Array.Empty<string>());
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("CLIENTE_APP", policy => policy.RequireRole("CLIENTE_APP", "ADMINISTRADOR_GENERAL"));
            options.AddPolicy("AGENTE_ATRACCIONES", policy => policy.RequireRole("AGENTE_ATRACCIONES", "ADMINISTRADOR_GENERAL"));
            options.AddPolicy("ADMINISTRADOR_GENERAL", policy => policy.RequireRole("ADMINISTRADOR_GENERAL"));
        });

        return services;
    }

    private static async Task WriteApiErrorAsync(
        HttpResponse response,
        string path,
        int status,
        string error,
        IReadOnlyCollection<string> details)
    {
        response.StatusCode = status;
        response.ContentType = "application/json; charset=utf-8";

        var payload = ApiErrorResponse.Create(status, error, path, details);

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        await response.WriteAsync(JsonSerializer.Serialize(payload, options));
    }
}

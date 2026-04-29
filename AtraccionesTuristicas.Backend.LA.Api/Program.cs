using AtraccionesTuristicas.Backend.LA.Api.Extensions;
using AtraccionesTuristicas.Backend.LA.Api.Middleware;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddCustomApiVersioning();
builder.Services.AddCustomCors(builder.Configuration);
builder.Services.AddCustomAuthentication(builder.Configuration);
builder.Services.AddCustomSwagger();
builder.Services.AddProjectDependencies(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();

var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    ForwardLimit = null
};

// Render runs behind a proxy/load-balancer; trust forwarded headers from the platform.
forwardedHeadersOptions.KnownIPNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();

app.UseForwardedHeaders(forwardedHeadersOptions);

var swaggerEnabled = app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled");
if (swaggerEnabled)
{
    var requireSwaggerApiKey = app.Configuration.GetValue("Swagger:RequireApiKey", true);
    var swaggerApiKey = app.Configuration["Swagger:ApiKey"];
    var swaggerConfigured = app.Environment.IsDevelopment() ||
        !requireSwaggerApiKey ||
        !string.IsNullOrWhiteSpace(swaggerApiKey);

    if (swaggerConfigured)
    {
        if (requireSwaggerApiKey)
        {
            app.UseMiddleware<SwaggerProtectionMiddleware>();
        }

        app.UseCustomSwagger();
    }
}

app.UseHttpsRedirection();

app.UseCors(CorsExtensions.DefaultCorsPolicy);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

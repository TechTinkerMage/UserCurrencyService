using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Shared;

var builder = WebApplication.CreateBuilder(args);

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()
                  ?? new JwtSettings();

if (string.IsNullOrWhiteSpace(jwtSettings.Secret))
    throw new InvalidOperationException(
        "JwtSettings:Secret is not configured. " +
        "Set the JWT_SECRET environment variable.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.Secret))
        };
    });

builder.Services.AddAuthorization();
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors();

app.Map("/swagger/user-service/v1/swagger.json", async context =>
{
    var userServiceUrl = app.Configuration["ServiceUrls:UserService"] ?? "http://user-service:8080";
    using var client = new HttpClient();
    try
    {
        var json = await client.GetStringAsync($"{userServiceUrl}/swagger/v1/swagger.json");
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(json);
    }
    catch
    {
        context.Response.StatusCode = 502;
        await context.Response.WriteAsync("User Service unavailable");
    }
});

app.Map("/swagger/finance-service/v1/swagger.json", async context =>
{
    var financeServiceUrl = app.Configuration["ServiceUrls:FinanceService"] ?? "http://finance-service:8080";
    using var client = new HttpClient();
    try
    {
        var json = await client.GetStringAsync($"{financeServiceUrl}/swagger/v1/swagger.json");
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(json);
    }
    catch
    {
        context.Response.StatusCode = 502;
        await context.Response.WriteAsync("Finance Service unavailable");
    }
});

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/user-service/v1/swagger.json",
        "User Service API");
    options.SwaggerEndpoint(
        "/swagger/finance-service/v1/swagger.json",
        "Finance Service API");
    options.RoutePrefix = "swagger";
});

app.UseAuthentication();
app.UseAuthorization();
app.MapReverseProxy();

app.Run();

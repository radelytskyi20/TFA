using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Validation.AspNetCore;
using TFA.API.Features.Forums;
using TFA.Storage.Database;
using static OpenIddict.Abstractions.OpenIddictConstants;

var builder = WebApplication.CreateBuilder(args);

var issuer = builder.Configuration["OpenIddict:Issuer"]
    ?? throw new InvalidOperationException("OpenIddict issuer is not configured.");

var clientOrigin = builder.Configuration["Client:Origin"]
    ?? throw new InvalidOperationException("Client origin is not configured.");

var encryptionKey = builder.Configuration["OpenIddict:EncryptionKey"]
    ?? throw new InvalidOperationException("OpenIddict encryption key is not configured.");

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(clientOrigin)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddAuthentication(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);
builder.Services.AddAuthorization();

builder.Services.AddOpenIddict()
    .AddValidation(options =>
    {
        options.SetIssuer(new Uri(issuer));
        options.AddAudiences("tfa_resource_server");
        options.AddEncryptionKey(new SymmetricSecurityKey(Convert.FromBase64String(encryptionKey)));
        options.UseSystemNetHttp();
        options.UseAspNetCore();
    });

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<ApplicationDbContext>("tfadb");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/resource", (ClaimsPrincipal user) => Results.Ok(new
{
    message = "Protected resource accessed.",
    subject = user.FindFirst(Claims.Subject)?.Value,
    email = user.FindFirst(Claims.Email)?.Value
}))
.RequireAuthorization();

app.MapForumEndpoints();
app.Run();
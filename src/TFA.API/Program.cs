using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TFA.Storage.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddOpenIddict()
    .AddValidation(options =>
    {
        var encryptionKey = builder.Configuration["OpenIddict:EncryptionKey"]
            ?? throw new InvalidOperationException("OpenIddict encryption key is not configured.");

        options.SetIssuer("https://localhost:7139/");
        options.AddAudiences("tfa_resource_server");
        options.AddEncryptionKey(new SymmetricSecurityKey(Convert.FromBase64String(encryptionKey)));
        options.UseSystemNetHttp();
        options.UseAspNetCore();
    });

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<ApplicationDbContext>("tfadb");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.UseHttpsRedirection();
app.Run();
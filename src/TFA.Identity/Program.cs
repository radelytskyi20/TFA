using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Abstractions;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using TFA.Identity.Database;
using static OpenIddict.Abstractions.OpenIddictConstants;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorPages();

builder.AddNpgsqlDbContext<OpenIddictDbContext>("tfaidentitydb", configureDbContextOptions: options => options.UseOpenIddict());
builder.Services.AddOpenIddict()
    .AddServer(options =>
    {
        options.SetAuthorizationEndpointUris("/connect/authorize")
               .SetTokenEndpointUris("/connect/token");

        options.AllowAuthorizationCodeFlow()
               .AllowRefreshTokenFlow();

        var encryptionKey = builder.Configuration["OpenIddict:EncryptionKey"]
            ?? throw new InvalidOperationException("OpenIddict encryption key is not configured.");

        options.RequireProofKeyForCodeExchange();
        options.AddEncryptionKey(new SymmetricSecurityKey(Convert.FromBase64String(encryptionKey)));
        options.AddDevelopmentSigningCertificate();

        options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableTokenEndpointPassthrough();
    })
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore().UseDbContext<OpenIddictDbContext>();
    });

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();


await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<OpenIddictDbContext>();
    await context.Database.EnsureCreatedAsync();

    await CreateApplicationsAsync();
    await CreateScopesAsync();

    async Task CreateApplicationsAsync()
    {
        var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
        var reactSpaApplication = await manager.FindByClientIdAsync("react_spa");

        if (reactSpaApplication is not null)
            return;

        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = "react_spa",
            ClientType = ClientTypes.Public,
            RedirectUris = { new Uri("http://localhost:5173/callback") },
            Permissions =
            {
                Permissions.Endpoints.Authorization,
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.AuthorizationCode,
                Permissions.GrantTypes.RefreshToken,
                Permissions.ResponseTypes.Code,
                Permissions.Scopes.Email,
                Permissions.Scopes.Profile,
            },
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        };

        descriptor.AddScopePermissions("tfa_api");

        await manager.CreateAsync(descriptor);
    }

    async Task CreateScopesAsync()
    {
        var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictScopeManager>();
        var tfaApiScope = await manager.FindByNameAsync("tfa_api");

        if (tfaApiScope is not null)
            return;

        await manager.CreateAsync(new OpenIddictScopeDescriptor
        {
            Name = "tfa_api",
            Resources = { "tfa_resource_server" }
        });
    }
}

app.Run();

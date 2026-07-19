using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using TFA.Identity;
using TFA.Identity.Database;
using TFA.Identity.Entities;
using static OpenIddict.Abstractions.OpenIddictConstants;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var issuer = builder.Configuration["OpenIddict:Issuer"]
    ?? throw new InvalidOperationException("OpenIddict issuer is not configured.");

var clientOrigin = builder.Configuration["Client:Origin"]
    ?? throw new InvalidOperationException("Client origin is not configured.");

var encryptionKey = builder.Configuration["OpenIddict:EncryptionKey"]
    ?? throw new InvalidOperationException("OpenIddict encryption key is not configured.");

builder.Services.AddRazorPages();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(clientOrigin)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = IdentityAuthenticationDefaults.SessionScheme;
        options.DefaultChallengeScheme = IdentityAuthenticationDefaults.SessionScheme;
        options.DefaultSignInScheme = IdentityAuthenticationDefaults.SessionScheme;
    })
    .AddCookie(IdentityAuthenticationDefaults.SessionScheme, options =>
    {
        options.Cookie.Name = "TFA.Identity.Session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.AddNpgsqlDbContext<IdentityDbContext>(
    "tfaidentitydb",
    configureDbContextOptions: options => options.UseOpenIddict());

builder.Services.AddScoped<IPasswordHasher<IdentityAccount>, PasswordHasher<IdentityAccount>>();
builder.Services.AddScoped<IdentitySeeder>();

builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
            .UseDbContext<IdentityDbContext>();
    })
    .AddServer(options =>
    {
        options.SetIssuer(new Uri(issuer));
        options.SetAuthorizationEndpointUris("/connect/authorize");
        options.SetTokenEndpointUris("/connect/token");

        options.AllowAuthorizationCodeFlow();
        options.RegisterScopes(Scopes.Email);
        options.RequireProofKeyForCodeExchange();

        options.AddEncryptionKey(new SymmetricSecurityKey(Convert.FromBase64String(encryptionKey)));
        options.AddDevelopmentSigningCertificate();

        options.UseAspNetCore()
            .EnableAuthorizationEndpointPassthrough();
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.MapMethods(
    "/connect/authorize",
    [HttpMethods.Get, HttpMethods.Post],
    async (
        HttpContext context,
        IdentityDbContext dbContext,
        IOpenIddictScopeManager scopeManager,
        CancellationToken cancellationToken) =>
    {
        var request = context.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");
        
        var session = await context.AuthenticateAsync(IdentityAuthenticationDefaults.SessionScheme);
        var returnUrl = context.Request.PathBase + context.Request.Path + context.Request.QueryString;

        if (!session.Succeeded || session.Principal is null)
        {
            return Results.Challenge(
                new AuthenticationProperties { RedirectUri = returnUrl },
                [IdentityAuthenticationDefaults.SessionScheme]);
        }

        var accountIdValue = session.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(accountIdValue, out var accountId))
        {
            await context.SignOutAsync(IdentityAuthenticationDefaults.SessionScheme);
            return Results.Challenge(
                new AuthenticationProperties { RedirectUri = returnUrl },
                [IdentityAuthenticationDefaults.SessionScheme]);
        }

        var account = await dbContext.Accounts
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.AccountId == accountId, cancellationToken);

        if (account is null)
        {
            await context.SignOutAsync(IdentityAuthenticationDefaults.SessionScheme);
            return Results.Challenge(
                new AuthenticationProperties { RedirectUri = returnUrl },
                [IdentityAuthenticationDefaults.SessionScheme]);
        }

        var identity = new ClaimsIdentity(
            TokenValidationParameters.DefaultAuthenticationType,
            Claims.Name,
            Claims.Role);

        identity.SetClaim(Claims.Subject, account.AccountId.ToString());
        identity.SetClaim(Claims.Email, account.Email);
        identity.SetScopes(request.GetScopes());
        identity.SetResources(await scopeManager.ListResourcesAsync(identity.GetScopes()).ToListAsync(cancellationToken));
        identity.SetDestinations(static claim => claim.Type switch
        {
            Claims.Email when claim.Subject?.HasScope(Scopes.Email) is true =>
                [Destinations.AccessToken, Destinations.IdentityToken],
            _ => [Destinations.AccessToken]
        });

        return Results.SignIn(
            new ClaimsPrincipal(identity),
            authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    });

await using (var scope = app.Services.CreateAsyncScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
    await seeder.InitializeAsync();
}

app.Run();

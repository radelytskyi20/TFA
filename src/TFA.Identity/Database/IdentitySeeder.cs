using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using TFA.Identity.Entities;
using TFA.Identity.Helpers;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace TFA.Identity.Database;

public sealed class IdentitySeeder(
    IdentityDbContext dbContext,
    IOpenIddictApplicationManager applicationManager,
    IOpenIddictScopeManager scopeManager,
    IPasswordHasher<IdentityAccount> passwordHasher,
    IConfiguration configuration,
    IHostEnvironment environment)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
        await SynchronizeApplicationAsync(cancellationToken);
        await SynchronizeScopeAsync(cancellationToken);

        if (environment.IsDevelopment())
        {
            await SeedDevelopmentAccountAsync(cancellationToken);
        }
    }

    private async Task SynchronizeApplicationAsync(CancellationToken cancellationToken)
    {
        var clientOrigin = configuration["Client:Origin"]
            ?? throw new InvalidOperationException("Client origin is not configured.");

        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = "react_spa",
            ClientType = ClientTypes.Public,
            RedirectUris = { new Uri($"{clientOrigin.TrimEnd('/')}/callback") },
            Permissions =
            {
                Permissions.Endpoints.Authorization,
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.AuthorizationCode,
                Permissions.ResponseTypes.Code,
                Permissions.Scopes.Email
            },
            Requirements =
            {
                Requirements.Features.ProofKeyForCodeExchange
            }
        };

        descriptor.AddScopePermissions("tfa_api");

        var application = await applicationManager.FindByClientIdAsync("react_spa", cancellationToken);
        
        if (application is null)
        {
            await applicationManager.CreateAsync(descriptor, cancellationToken);
            return;
        }

        await applicationManager.UpdateAsync(application, descriptor, cancellationToken);
    }

    private async Task SynchronizeScopeAsync(CancellationToken cancellationToken)
    {
        var descriptor = new OpenIddictScopeDescriptor
        {
            Name = "tfa_api",
            Resources = { "tfa_resource_server" }
        };

        var scope = await scopeManager.FindByNameAsync("tfa_api", cancellationToken);
        
        if (scope is null)
        {
            await scopeManager.CreateAsync(descriptor, cancellationToken);
            return;
        }

        await scopeManager.UpdateAsync(scope, descriptor, cancellationToken);
    }

    private async Task SeedDevelopmentAccountAsync(CancellationToken cancellationToken)
    {
        var email = configuration["SeedUser:Email"]
            ?? throw new InvalidOperationException("Seed user email is not configured.");
        
        var password = configuration["SeedUser:Password"]
            ?? throw new InvalidOperationException("Seed user password is not configured.");
        
        var normalizedEmail = IdentityHelpers.NormalizeEmail(email);
        var developmentAccountExists = await dbContext.Accounts
            .AnyAsync(account => account.NormalizedEmail == normalizedEmail, cancellationToken);

        if (developmentAccountExists)
            return;

        var account = new IdentityAccount
        {
            AccountId = Guid.NewGuid(),
            Email = email.Trim(),
            NormalizedEmail = normalizedEmail
        };

        account.PasswordHash = passwordHasher.HashPassword(account, password);
        dbContext.Accounts.Add(account);
        
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

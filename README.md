# TFA

## Development login

The seeded development account uses `alice@tfa.local`.

To display its password from the AppHost user-secrets store in PowerShell:

```powershell
dotnet user-secrets list `
  --project src/TFA.AppHost/TFA.AppHost.csproj |
  Select-String "Parameters:identity-seed-password"
```
namespace TFA.Identity.Helpers;

public static class IdentityHelpers
{
    public static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();
}

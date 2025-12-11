namespace StarterPackAPIV2.Constants;

/// <summary>
/// Custom claim types yang digunakan di JWT token
/// Melengkapi System.Security.Claims.ClaimTypes yang sudah ada
/// </summary>
public static class ClaimTypeConstants
{
    /// <summary>
    /// Claim type untuk Role ID (Guid)
    /// </summary>
    public const string RoleId = "RoleId";

    /// <summary>
    /// Claim type untuk Full Name user
    /// </summary>
    public const string FullName = "FullName";
}

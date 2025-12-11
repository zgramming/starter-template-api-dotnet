namespace StarterPackAPIV2.Services.Interfaces;

/// <summary>
/// Interface untuk service yang menangani informasi user yang sedang login
/// </summary>
public interface ICurrentUserService
{
    // Basic User Info
    Guid? GetCurrentUserId();
    string? GetCurrentUsername();
    string? GetCurrentUserEmail();
    string? GetCurrentUserFullName();

    // Role Info
    string? GetCurrentUserRole();
    Guid? GetCurrentUserRoleId();

    // Authentication & Authorization Helpers
    bool IsAuthenticated();
    bool IsInRole(string roleCode);
    bool IsSuperAdmin();
    bool IsAdmin();

    // Debugging
    Dictionary<string, string> GetAllClaims();
}

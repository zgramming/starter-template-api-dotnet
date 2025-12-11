using System.Security.Claims;
using StarterPackAPIV2.Constants;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

/// <summary>
/// Service untuk mendapatkan informasi user yang sedang login dari JWT token
/// Menggunakan IHttpContextAccessor untuk akses ClaimsPrincipal
/// </summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    /// <summary>
    /// Lazy property untuk akses ClaimsPrincipal (caching untuk performa)
    /// </summary>
    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    /// <summary>
    /// Mendapatkan User ID dari JWT token
    /// </summary>
    /// <returns>Guid user ID, atau null jika tidak authenticated</returns>
    public Guid? GetCurrentUserId()
    {
        var userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    /// <summary>
    /// Mendapatkan Username dari JWT token
    /// </summary>
    /// <returns>Username, atau null jika tidak authenticated</returns>
    public string? GetCurrentUsername()
    {
        return User?.FindFirst(ClaimTypes.Name)?.Value;
    }

    /// <summary>
    /// Mendapatkan Email dari JWT token
    /// </summary>
    /// <returns>Email, atau null jika tidak authenticated</returns>
    public string? GetCurrentUserEmail()
    {
        return User?.FindFirst(ClaimTypes.Email)?.Value;
    }

    /// <summary>
    /// Mendapatkan Role Code dari JWT token (SUPERADMIN/ADMIN/USER)
    /// </summary>
    /// <returns>Role code, atau null jika tidak authenticated</returns>
    public string? GetCurrentUserRole()
    {
        return User?.FindFirst(ClaimTypes.Role)?.Value;
    }

    /// <summary>
    /// Mendapatkan Role ID dari JWT token
    /// </summary>
    /// <returns>Guid role ID, atau null jika tidak authenticated</returns>
    public Guid? GetCurrentUserRoleId()
    {
        var roleIdClaim = User?.FindFirst(ClaimTypeConstants.RoleId)?.Value;
        return Guid.TryParse(roleIdClaim, out var roleId) ? roleId : null;
    }

    /// <summary>
    /// Mendapatkan Full Name dari JWT token
    /// </summary>
    /// <returns>Full name, atau null jika tidak authenticated</returns>
    public string? GetCurrentUserFullName()
    {
        return User?.FindFirst(ClaimTypeConstants.FullName)?.Value;
    }

    /// <summary>
    /// Mengecek apakah user sudah authenticated (sudah login dengan JWT valid)
    /// </summary>
    /// <returns>true jika authenticated, false jika tidak</returns>
    public bool IsAuthenticated()
    {
        return User?.Identity?.IsAuthenticated ?? false;
    }

    /// <summary>
    /// Mengecek apakah user memiliki role tertentu
    /// </summary>
    /// <param name="roleCode">Role code yang ingin dicek (SUPERADMIN/ADMIN/USER)</param>
    /// <returns>true jika user memiliki role tersebut, false jika tidak</returns>
    public bool IsInRole(string roleCode)
    {
        if (User == null) return false;
        return User.IsInRole(roleCode);
    }

    /// <summary>
    /// Mengecek apakah user adalah SuperAdmin
    /// </summary>
    /// <returns>true jika SuperAdmin, false jika tidak</returns>
    public bool IsSuperAdmin()
    {
        return IsInRole(RoleCodes.SuperAdmin);
    }

    /// <summary>
    /// Mengecek apakah user adalah Admin (termasuk SuperAdmin)
    /// </summary>
    /// <returns>true jika Admin atau SuperAdmin, false jika tidak</returns>
    public bool IsAdmin()
    {
        return IsInRole(RoleCodes.SuperAdmin) || IsInRole(RoleCodes.Admin);
    }

    /// <summary>
    /// Mendapatkan semua claims dari JWT token (untuk debugging)
    /// </summary>
    /// <returns>Dictionary of claim type and value</returns>
    public Dictionary<string, string> GetAllClaims()
    {
        if (User == null) return [];

        return User.Claims.ToDictionary(
            claim => claim.Type,
            claim => claim.Value
        );
    }
}

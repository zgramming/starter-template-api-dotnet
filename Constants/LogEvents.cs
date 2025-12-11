namespace StarterPackAPIV2.Constants;

public static class LogEvents
{
    // Authentication & Authorization Events (1000-1999)
    public const int Login = 1000;
    public const int LoginFailed = 1001;
    public const int Logout = 1002;
    public const int RefreshToken = 1003;
    public const int RefreshTokenFailed = 1004;
    public const int UnauthorizedAccess = 1005;
    public const int InvalidToken = 1006;

    // User Management Events (2000-2999)
    public const int UserCreated = 2000;
    public const int UserUpdated = 2001;
    public const int UserDeleted = 2002;
    public const int UserRetrieved = 2003;
    public const int UserNotFound = 2004;
    public const int UserValidationFailed = 2005;

    // Role Management Events (3000-3999)
    public const int RoleCreated = 3000;
    public const int RoleUpdated = 3001;
    public const int RoleDeleted = 3002;
    public const int RoleRetrieved = 3003;
    public const int RoleNotFound = 3004;
    public const int RoleValidationFailed = 3005;

    // Access Control Events (4000-4999)
    public const int PermissionGranted = 4000;
    public const int PermissionDenied = 4001;
    public const int AccessCategoryCreated = 4002;
    public const int AccessCategoryUpdated = 4003;
    public const int AccessCategoryDeleted = 4004;

    // Master Data Events (5000-5999)
    public const int MasterDataCreated = 5000;
    public const int MasterDataUpdated = 5001;
    public const int MasterDataDeleted = 5002;
    public const int MasterDataRetrieved = 5003;
    public const int MasterDataNotFound = 5004;

    // Application Module & Menu Events (6000-6999)
    public const int ModuleCreated = 6000;
    public const int ModuleUpdated = 6001;
    public const int ModuleDeleted = 6002;
    public const int MenuCreated = 6003;
    public const int MenuUpdated = 6004;
    public const int MenuDeleted = 6005;

    // Database Events (7000-7999)
    public const int DatabaseError = 7000;
    public const int DatabaseConnectionFailed = 7001;
    public const int DatabaseQueryExecuted = 7002;
    public const int DatabaseMigration = 7003;

    // Cache Events (8000-8999)
    public const int CacheHit = 8000;
    public const int CacheMiss = 8001;
    public const int CacheSet = 8002;
    public const int CacheRemoved = 8003;
    public const int CacheError = 8004;

    // API Request Events (9000-9999)
    public const int ApiRequestStarted = 9000;
    public const int ApiRequestCompleted = 9001;
    public const int ApiRequestFailed = 9002;
    public const int ValidationError = 9003;
    public const int BadRequest = 9004;
    public const int NotFound = 9005;
    public const int ServerError = 9006;
}

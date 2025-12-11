using StarterPackAPIV2.Data;
using StarterPackAPIV2.Repositories;
using StarterPackAPIV2.Repositories.Interfaces;
using StarterPackAPIV2.Services;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Extensions;

/// <summary>
/// Extension methods untuk clean dependency injection registration
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Register semua repositories ke DI container
    /// </summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // Generic Repository
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        // Specific Repositories
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IApplicationCategoryRepository, ApplicationCategoryRepository>();
        services.AddScoped<IApplicationModuleRepository, ApplicationModuleRepository>();
        services.AddScoped<IApplicationMenuRepository, ApplicationMenuRepository>();
        services.AddScoped<IMasterCategoryRepository, MasterCategoryRepository>();
        services.AddScoped<IMasterDataRepository, MasterDataRepository>();
        services.AddScoped<IMasterDataParameterRepository, MasterDataParameterRepository>();
        services.AddScoped<IParameterRepository, ParameterRepository>();
        services.AddScoped<IPermissionTypeRepository, PermissionTypeRepository>();
        services.AddScoped<IAccessCategoryRepository, AccessCategoryRepository>();
        services.AddScoped<IAccessModuleRepository, AccessModuleRepository>();
        services.AddScoped<IAccessMenuRepository, AccessMenuRepository>();
        services.AddScoped<IAccessMenuPermissionRepository, AccessMenuPermissionRepository>();

        return services;
    }

    /// <summary>
    /// Register semua business services ke DI container
    /// </summary>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        // Security Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAccessControlService, AccessControlService>();

        // Business Logic Services
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IApplicationCategoryService, ApplicationCategoryService>();
        services.AddScoped<IApplicationModuleService, ApplicationModuleService>();
        services.AddScoped<IApplicationMenuService, ApplicationMenuService>();
        services.AddScoped<IMasterCategoryService, MasterCategoryService>();
        services.AddScoped<IMasterDataService, MasterDataService>();
        services.AddScoped<IParameterService, ParameterService>();

        return services;
    }
}

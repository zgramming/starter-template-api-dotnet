using StarterPackAPIV2.Constants;
using StarterPackAPIV2.Extensions.Mappings;
using StarterPackAPIV2.Models.Common;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Repositories.Interfaces;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class UserService(
    IUserRepository repository,
    IPasswordService passwordService,
    ILogger<UserService> logger) : IUserService
{
    private readonly IUserRepository _repository = repository;
    private readonly IPasswordService _passwordService = passwordService;
    private readonly ILogger<UserService> _logger = logger;

    public async Task<PagedResponse<UserDto>> GetAllAsync(PagedRequest request)
    {
        var result = await _repository.GetPagedAsync(
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            filter: u => u.Status,
            orderBy: request.SortBy switch
            {
                "username" => q => request.SortDescending ? q.OrderByDescending(u => u.Username) : q.OrderBy(u => u.Username),
                "email" => q => request.SortDescending ? q.OrderByDescending(u => u.Email) : q.OrderBy(u => u.Email),
                "fullname" => q => request.SortDescending ? q.OrderByDescending(u => u.FullName) : q.OrderBy(u => u.FullName),
                _ => q => q.OrderBy(u => u.Username)
            },
            includeProperties: (u) => u.Role
        );

        var dtos = result.Items.Select(u => u.ToDto()).ToList();

        return new PagedResponse<UserDto>
        {
            Data = dtos,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalCount,
            TotalPages = result.TotalPages
        };
    }

    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        _logger.LogInformation(LogEvents.UserRetrieved, "Fetching user with ID {UserId}", id);

        var user = await _repository.GetWithRoleAsync(id);

        if (user == null)
        {
            _logger.LogWarning(LogEvents.UserNotFound, "User {UserId} not found", id);
            return null;
        }

        _logger.LogInformation(LogEvents.UserRetrieved, "User {UserId} retrieved successfully", id);
        return user.ToDto();
    }

    public async Task<UserDto?> GetByUsernameAsync(string username)
    {
        var user = await _repository.GetByUsernameAsync(username);
        if (user == null) return null;

        return user.ToDto();
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, Guid? createdBy)
    {
        _logger.LogInformation(
            LogEvents.UserCreated,
            "Creating new user {Username} by {CreatedBy}",
            request.Username,
            createdBy);

        var passwordHash = _passwordService.HashPassword(request.Password);
        var user = request.ToEntity(passwordHash, createdBy);

        await _repository.AddAsync(user);

        var createdUser = await _repository.GetWithRoleAsync(user.Id);

        _logger.LogInformation(
            LogEvents.UserCreated,
            "User {Username} created successfully with ID {UserId}",
            request.Username,
            user.Id);

        return createdUser!.ToDto();
    }

    public async Task<UserDto?> UpdateAsync(Guid id, UpdateUserRequest request, Guid? updatedBy)
    {
        _logger.LogInformation(
            LogEvents.UserUpdated,
            "Updating user {UserId} by {UpdatedBy}",
            id,
            updatedBy);

        var user = await _repository.GetByIdAsync(id);

        if (user == null)
        {
            _logger.LogWarning(LogEvents.UserNotFound, "Cannot update - User {UserId} not found", id);
            return null;
        }

        user.UpdateFromRequest(request, updatedBy);

        await _repository.UpdateAsync(user);

        var updatedUser = await _repository.GetWithRoleAsync(id);

        _logger.LogInformation(
            LogEvents.UserUpdated,
            "User {UserId} updated successfully",
            id);

        return updatedUser!.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid? deletedBy)
    {
        _logger.LogInformation(
            LogEvents.UserDeleted,
            "Deleting user {UserId} by {DeletedBy}",
            id,
            deletedBy);

        var user = await _repository.GetByIdAsync(id);

        if (user == null)
        {
            _logger.LogWarning(LogEvents.UserNotFound, "Cannot delete - User {UserId} not found", id);
            return false;
        }

        user.UpdatedBy = deletedBy;
        await _repository.DeleteAsync(id);

        _logger.LogInformation(LogEvents.UserDeleted, "User {UserId} deleted successfully", id);
        return true;
    }

    public async Task<bool> ChangePasswordAsync(Guid id, string newPassword, Guid? updatedBy)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user == null) return false;

        user.PasswordHash = _passwordService.HashPassword(newPassword);
        user.UpdatedBy = updatedBy;

        await _repository.UpdateAsync(user);
        return true;
    }

    public async Task<bool> UsernameExistsAsync(string username, Guid? excludeUserId = null)
    {
        return await _repository.UsernameExistsAsync(username, excludeUserId);
    }

    public async Task<bool> EmailExistsAsync(string email, Guid? excludeUserId = null)
    {
        return await _repository.EmailExistsAsync(email, excludeUserId);
    }
}

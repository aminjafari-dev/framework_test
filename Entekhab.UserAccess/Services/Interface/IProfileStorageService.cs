using Microsoft.AspNetCore.Http;

namespace Entekhab.Services.UserAccess.Services.Interface;

/// <summary>
/// Defines storage operations for user profile assets.
/// </summary>
public interface IProfileStorageService
{
    Task<string> SaveProfileImageAsync(Guid userId, IFormFile image, CancellationToken cancellationToken = default);

    Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}


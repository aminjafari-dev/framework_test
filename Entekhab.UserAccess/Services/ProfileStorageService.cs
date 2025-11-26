using Entekhab.Services.UserAccess.Services.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.IO;

namespace Entekhab.Services.UserAccess.Services;

/// <summary>
/// Stores profile images on the local file system under wwwroot/uploads.
/// </summary>
public class ProfileStorageService : IProfileStorageService
{
    private readonly string _rootPath;
    private readonly ILogger<ProfileStorageService> _logger;
    private readonly int _expiryMinutes;

    public ProfileStorageService(IWebHostEnvironment environment, IConfiguration configuration, ILogger<ProfileStorageService> logger)
    {
        _rootPath = Path.Combine(environment.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot"), "uploads");
        Directory.CreateDirectory(_rootPath);
        _logger = logger;
        _expiryMinutes = configuration.GetValue<int?>("Storage:ProfileImages:ExpireMinutes") ?? 60;
    }

    public async Task<string> SaveProfileImageAsync(Guid userId, IFormFile image, CancellationToken cancellationToken = default)
    {
        var userFolder = Path.Combine(_rootPath, userId.ToString("N"));
        Directory.CreateDirectory(userFolder);

        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(image.FileName)}";
        var fullPath = Path.Combine(userFolder, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await image.CopyToAsync(stream, cancellationToken);

        _logger.LogInformation("Saved profile image for user {UserId} at {Path}. Cache expiry configured at {Expiry} minutes.", userId, fullPath, _expiryMinutes);
        return $"uploads/{userId:N}/{fileName}";
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return Task.CompletedTask;
        }

        var fullPath = Path.Combine(_rootPath, relativePath.Replace("uploads/", string.Empty, StringComparison.OrdinalIgnoreCase));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("Deleted profile image at {Path}", fullPath);
        }

        return Task.CompletedTask;
    }
}


using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using YK.Application.Common.Interfaces;

namespace YK.Infrastructure.ExternalServices;

/// <summary>
/// Stores files (images/audio) under wwwroot/uploads/{subFolder}/yyyy/MM/{uuid}.{ext}.
/// Returns relative paths (without leading "/") for storage in the database.
/// </summary>
public sealed class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<FileStorageService> _logger;

    private static readonly HashSet<string> AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly HashSet<string> AllowedAudioExtensions = [".mp3", ".wav"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public FileStorageService(IWebHostEnvironment env, ILogger<FileStorageService> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task<string> SaveAsync(Stream content, string subFolder, string fileExtension, CancellationToken ct = default)
    {
        var ext = fileExtension.ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(ext) && !AllowedAudioExtensions.Contains(ext))
            throw new InvalidOperationException($"File extension '{ext}' is not allowed.");

        var now = DateTime.UtcNow;
        var relativeDir = Path.Combine("uploads", subFolder, now.Year.ToString(), now.Month.ToString("D2"));
        var physicalDir = Path.Combine(_env.WebRootPath, relativeDir);
        Directory.CreateDirectory(physicalDir);

        var fileName = $"{Guid.CreateVersion7()}{ext}";
        var physicalPath = Path.Combine(physicalDir, fileName);
        var relativePath = Path.Combine(relativeDir, fileName).Replace('\\', '/');

        await using var fileStream = File.Create(physicalPath);
        await content.CopyToAsync(fileStream, ct);

        _logger.LogInformation("Saved file to {Path}", relativePath);
        return relativePath;
    }

    public async Task DeleteAsync(string relativePath, CancellationToken ct = default)
    {
        var physicalPath = Path.Combine(_env.WebRootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(physicalPath))
        {
            File.Delete(physicalPath);
            _logger.LogInformation("Deleted file at {Path}", relativePath);
        }
        await Task.CompletedTask;
    }

    public string GetPublicUrl(string relativePath)
        => "/" + relativePath.Replace('\\', '/');
}

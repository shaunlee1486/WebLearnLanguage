namespace YK.Application.Common.Interfaces;

/// <summary>
/// Saves and retrieves files (images, audio) from local storage under wwwroot/uploads.
/// The DB stores only the relative path returned by SaveAsync.
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Saves the content stream to storage and returns the relative URL path
    /// (e.g. "uploads/words/2026/06/{uuid}.mp3").
    /// </summary>
    Task<string> SaveAsync(Stream content, string subFolder, string fileExtension, CancellationToken ct = default);

    /// <summary>Deletes the file at the given relative path.</summary>
    Task DeleteAsync(string relativePath, CancellationToken ct = default);

    /// <summary>Returns the public URL or path for serving the file (e.g. for &lt;img src="..."&gt;).</summary>
    string GetPublicUrl(string relativePath);
}

using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using YK.Application.Common.Interfaces;

namespace YK.Infrastructure.ExternalServices;

/// <summary>
/// Fetches IPA phonetics and audio for English words from dictionaryapi.dev.
/// For zh/ja, returns a result indicating Web Speech API should be used (client-side JS interop).
/// Uses HttpClientFactory and is registered with Polly retry in DI.
/// </summary>
public sealed class DictionaryApiService : IDictionaryApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DictionaryApiService> _logger;

    private static readonly HashSet<string> WebSpeechLanguages = ["zh", "ja", "ko"];

    public DictionaryApiService(HttpClient httpClient, ILogger<DictionaryApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<PronunciationResult?> FetchPronunciationAsync(
        string word,
        string languageCode,
        CancellationToken ct = default)
    {
        if (WebSpeechLanguages.Contains(languageCode.ToLower()))
        {
            // Client-side Web Speech API handles zh/ja pronunciation — no file stored
            return new PronunciationResult(null, null, UseWebSpeechApi: true);
        }

        if (languageCode.ToLower() != "en")
            return null; // Unsupported language — fallback to manual entry

        try
        {
            var url = $"en/{Uri.EscapeDataString(word)}";
            var response = await _httpClient.GetFromJsonAsync<DictionaryApiEntry[]>(url, ct);

            if (response is null || response.Length == 0)
                return null;

            var entry = response[0];
            var ipa = entry.Phonetic
                      ?? entry.Phonetics?.FirstOrDefault(p => !string.IsNullOrEmpty(p.Text))?.Text;
            var audioUrl = entry.Phonetics?.FirstOrDefault(p => !string.IsNullOrEmpty(p.Audio))?.Audio;

            return new PronunciationResult(ipa, audioUrl, UseWebSpeechApi: false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch pronunciation for word '{Word}' (lang={Lang})", word, languageCode);
            return null;
        }
    }

    // ── Private DTOs for deserializing dictionaryapi.dev response ───────────
    private record DictionaryApiEntry(string? Phonetic, DictionaryApiPhonetic[]? Phonetics);
    private record DictionaryApiPhonetic(string? Text, string? Audio);
}

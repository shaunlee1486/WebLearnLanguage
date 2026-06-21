namespace YK.Application.Common.Interfaces;

/// <summary>Result of fetching pronunciation data for a word.</summary>
public record PronunciationResult(string? Ipa, string? AudioUrl, bool UseWebSpeechApi);

/// <summary>
/// Fetches IPA phonetics and audio for a word from an external dictionary API
/// (e.g. dictionaryapi.dev for English; returns null for zh/ja to trigger Web Speech API fallback).
/// </summary>
public interface IDictionaryApiService
{
    Task<PronunciationResult?> FetchPronunciationAsync(string word, string languageCode, CancellationToken ct = default);
}

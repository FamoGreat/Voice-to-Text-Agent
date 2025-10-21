namespace VoiceToTextAgentApi.Services.IServces;

public interface IVoiceToTextService
{
    Task<string> TranscribeAsync(string audioFilePath);
    Task<string> TranslateAsync(string audioFilePath);
}

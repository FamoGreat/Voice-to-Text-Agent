using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Audio;
using VoiceToTextAgentApi.Services.IServces;
using VoiceToTextAgentApi.Settings;

namespace VoiceToTextAgentApi.Services;

public class VoiceToTextService : IVoiceToTextService
{
    private readonly AudioClient _audioClient;
    private readonly ILogger<VoiceToTextService> _logger;
    public VoiceToTextService(OpenAIClient openAIClient, ILogger<VoiceToTextService> logger, IOptions<OpenAISettings> openAiSettings)
    {
        _audioClient = openAIClient.GetAudioClient(openAiSettings.Value.VoiceModel);
        _logger = logger;

    }
    public async Task<string> TranscribeAsync(string audioFilePath)
    {
        AudioTranscription transcription = await _audioClient.TranscribeAudioAsync(audioFilePath);

        return transcription.Text;
    }


    public async Task<string> TranslateAsync(string audioFilePath)
    {
        AudioTranslation transcription = await _audioClient.TranslateAudioAsync(audioFilePath);

        return transcription.Text;
    }
}

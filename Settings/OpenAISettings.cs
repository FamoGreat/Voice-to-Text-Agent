namespace VoiceToTextAgentApi.Settings;

public class OpenAISettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string VoiceModel { get; set; } = string.Empty;
    public string ChatModel { get; set; } = string.Empty;

}
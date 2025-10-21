using VoiceToTextAgentApi.Models;

namespace VoiceToTextAgentApi.Services.IServces;

public interface IChatService
{
    Task<ChatResponse> ProcessChatAsync(ChatRequest request);

}

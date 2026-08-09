using LocalAi.Client.Models;

namespace LocalAiChat.AiLibrary.Network
{
    public interface IAICommunicationManager
    {
        Task MakeAICallAsync(List<ChatRequestMessage> ConversationHistory, string userPrompt)
        {
            return Task.CompletedTask;
        }
    }
}
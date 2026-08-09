using AI_Harness.Network;
using LocalAi.Client.Models;
using LocalAiChat.AiLibrary.AI_ConversationHelper;
using LocalAiChat.AiLibrary.AI_Models;
using Microsoft.Extensions.Options;

namespace LocalAiChat.AiLibrary.Network
{
    public class AINetworkManager : IAICommunicationManager
    {
        private readonly AiConfig _config;
        private readonly INotificationService _chatSessionService;

        public AINetworkManager(IOptions<AiConfig> config, INotificationService chatSessionService)
        {
            _config = config.Value;
            _chatSessionService = chatSessionService;
        }

        public async Task MakeAICallAsync(List<ChatRequestMessage> ConversationHistory, string userPrompt)
        {
            ConversationHistory = _chatSessionService.GetHistory();
            ConversationHistory.Add(new ChatRequestMessage("user", userPrompt));

            var request = new ChatRequest(
                Model: _config.ModelName ?? "gemma4:12b-helper",
                Messages: ConversationHistory
            );

            var networkClient = new AI_Network(_config.ApiKey ?? string.Empty, _config.Url ?? string.Empty, request);
            ChatCompletionResponse? response = await networkClient.GetAiClientAsync();

            if (response?.Choices is { Count: > 0 } choices && choices[0].Message != null)
            {
                ConversationHistory.Add(new ChatRequestMessage(choices[0].Message.Role, choices[0].Message.Content));
            }

            _chatSessionService.SaveHistory(ConversationHistory);
        }
    }
}
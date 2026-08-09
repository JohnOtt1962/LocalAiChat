using LocalAi.Client.Models;

namespace LocalAiChat.AiLibrary.AI_ConversationHelper
{
    public interface INotificationService
    {
        List<ChatRequestMessage> GetHistory();
        void SaveHistory(List<ChatRequestMessage> history);
        void ClearHistory();
    }
}
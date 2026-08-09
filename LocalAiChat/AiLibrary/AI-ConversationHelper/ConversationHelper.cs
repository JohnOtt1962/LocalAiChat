using LocalAi.Client.Models;
using LocalAiChat.AiLibrary.AI_ConversationHelper;
using System.Text.Json;

public class ChatSessionService : INotificationService
{
    private const string SessionKey = "ChatHistory";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ChatSessionService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    public List<ChatRequestMessage> GetHistory()
    {
        var json = Session.GetString(SessionKey);
        if (string.IsNullOrEmpty(json))
        {
            return new List<ChatRequestMessage>();
        }

        return JsonSerializer.Deserialize<List<ChatRequestMessage>>(json) ?? new List<ChatRequestMessage>();
    }

    public void SaveHistory(List<ChatRequestMessage> history)
    {
        var json = JsonSerializer.Serialize(history);
        Session.SetString(SessionKey, json);
    }

    public void ClearHistory()
    {
        Session.Remove(SessionKey);
    }
}
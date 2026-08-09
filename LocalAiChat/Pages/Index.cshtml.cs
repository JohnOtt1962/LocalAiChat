using AI_Harness.Network;
using LocalAi.Client.Models;
using LocalAiChat.AiLibrary.AI_ConversationHelper;
using LocalAiChat.AiLibrary.AI_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace AI_Harness.Pages;

public class IndexModel : PageModel
{
    private readonly AiConfig _config;
    private readonly INotificationService _chatSessionService;

    public IndexModel(IOptions<AiConfig> config, INotificationService chatSessionService)
    {
        _config = config.Value;
        _chatSessionService = chatSessionService;
    }

    [BindProperty]
    public string UserPrompt { get; set; } = string.Empty;

    public List<ChatRequestMessage> ConversationHistory { get; set; } = new();

    public void OnGet()
    {
        ConversationHistory = _chatSessionService.GetHistory();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ConversationHistory = _chatSessionService.GetHistory();

        if (string.IsNullOrWhiteSpace(UserPrompt))
        {
            return Page();
        }

        ConversationHistory.Add(new ChatRequestMessage("user", UserPrompt));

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
        ModelState.Clear();
        UserPrompt = string.Empty;

        return Page();
    }
}
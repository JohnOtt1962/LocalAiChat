using LocalAi.Client.Models;
using LocalAiChat.AiLibrary.AI_ConversationHelper;
using LocalAiChat.AiLibrary.Network;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AI_Harness.Pages;

public class IndexModel : PageModel
{
    private readonly INotificationService _chatSessionService;
    private readonly IAICommunicationManager _aICommunicationManager;

    public IndexModel(IAICommunicationManager aICommunicationManager, INotificationService chatSessionService)
    {
        _chatSessionService = chatSessionService;
        _aICommunicationManager = aICommunicationManager;
    }

    [BindProperty]
    public string UserPrompt { get; set; } = string.Empty;
    [BindProperty]
    public bool Disabled { get; set;}
    [BindProperty]
    public string SubmitText { get; set; } = "Send";
    public List<ChatRequestMessage> ConversationHistory { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        ConversationHistory = _chatSessionService.GetHistory();

        if (string.IsNullOrWhiteSpace(UserPrompt))
        {
            return Page();
        }

        await _aICommunicationManager.MakeAICallAsync(ConversationHistory, UserPrompt);
        ConversationHistory = _chatSessionService.GetHistory();

        ModelState.Clear();
        UserPrompt = string.Empty;
        Disabled = false;
        SubmitText = "Send";

        return Page();
    }
}
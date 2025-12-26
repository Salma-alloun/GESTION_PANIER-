using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class ChatModel : PageModel
{
    private readonly ChatbotAgentService _chat;

    public ChatModel(ChatbotAgentService chat)
    {
        _chat = chat;
    }

    [BindProperty]
    public string Message { get; set; } = "";

    public string Response { get; set; } = "";

    public async Task OnPostAsync()
    {
        Response = await _chat.AskAsync(Message);
    }
}

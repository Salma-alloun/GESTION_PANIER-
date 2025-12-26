using System.Text;
using System.Text.Json;

public class ChatbotAgentService
{
    private readonly HttpClient _http;

    public ChatbotAgentService(HttpClient http)
    {
        _http = http;
    }

    public Task<string> AskAsync(string userMessage)
    {
        // Réponse simulée (TEMPORAIRE)
        return Task.FromResult(
            $"🤖 Chatbot : j’ai bien reçu ton message → \"{userMessage}\""
        );
    }

}

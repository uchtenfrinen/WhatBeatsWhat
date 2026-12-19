using System.Net.Http.Json;

namespace WhatBeatsWhat.ServiceAI;

public record AiRequest(string Model, List<ChatMessage> Messages, bool Stream);
public record AiResponse(List<AiChoice> Choices);
public record AiChoice(AiMessage? Message);
public record AiMessage(string Role, string Content);

public class Agent
{
    private readonly HttpClient http;

    public Agent(HttpClient http)
    {
        this.http = http;   
    }

    public async Task<string> AskAsync(string question, List<string> moves)
    {
        string system = "You help with the game What Beats What. Moves in circular order: " + string.Join(", ", moves) + 
                        "Each move beats the previous (n-1)/2 moves and loses to the next (n-1)/2. Answer using only these moves.";
        var messages = new List<ChatMessage>
        {
            new ChatMessage
            {
                Role = "system", 
                Message = system
            },
            new ChatMessage
            {
                Role = "user", 
                Message = question
            }
        };
        var request = new AiRequest("openai/gpt-oss-120b", messages, false);
        var response = await http.PostAsJsonAsync("api/chat", request);
        response.EnsureSuccessStatusCode();
        var data = await response.Content.ReadFromJsonAsync<AiResponse>();
        if (data == null || data.Choices.Count == 0)
            return "No answer.";
        return data.Choices[0].Message.Content;
    }
    
}
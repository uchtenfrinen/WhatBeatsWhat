using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using WhatBeatsWhat.Game;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using WhatBeatsWhat.ServiceAI;


namespace WhatBeatsWhat.Pages;

public partial class Game
{
    [Inject] private HttpClient HttpClient { get; set; } = default!;
    [Inject] private GameSettings Settings { get; set; } = default!;
    [Inject] private Agent Agent { get; set; } = default!;
    
    Random random = new Random();
    
    private GameExodus? result;
    private int computerIndex;
    private byte[] key = default!;
    private string hash = "";
    private int? playerMoveIndex;
    
    private List<ChatMessage> chatMessages = new();
    private string question = "";
    private bool isThinking;
    
    protected override async Task OnInitializedAsync()
    {
        await Settings.LoadNamesAsync(HttpClient);
        StartRound();
    }
    
    private void Play(int playerIndex)
    {
        playerMoveIndex = playerIndex;
        result = GameRules.Decide(playerIndex, computerIndex, Settings.Moves.Count);
    }

    private void StartRound()
    {
        computerIndex = random.Next(Settings.Moves.Count);
        key = RandomNumberGenerator.GetBytes(32);
        byte[] data = Encoding.UTF8.GetBytes(Settings.Moves[computerIndex].Name);
        hash = Convert.ToHexString(HMACSHA256.HashData(key, data));
    }
    
    private void RestartRound()
    {
        playerMoveIndex = null;
        result = null;
        StartRound();
    }
    
    private async Task SendMessage()
    {
        if (isThinking || string.IsNullOrWhiteSpace(question))
            return;
        string text = question;
        chatMessages.Add(new ChatMessage
        {
            Role = "user", Message = text
        });
        question = "";
        isThinking = true;
        try
        {
            List<string> moves = Settings.Moves.Select(x => x.Name).ToList();
            string answer = await Agent.AskAsync(text, moves);
            chatMessages.Add(new ChatMessage
            {
                Role = "assistant", Message = answer
            });
        }
        catch
        {
            chatMessages.Add(new ChatMessage
            {
                Role = "assistant", Message = "Agent is unavailable."
            });
        }
        isThinking = false;
    }
}
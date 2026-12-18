using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using WhatBeatsWhat.Game;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace WhatBeatsWhat.Pages;

public partial class Game
{
    [Inject] private HttpClient HttpClient { get; set; } = default!;
    private GameExodus? result;
    private int computerIndex;
    private byte[] key = default!;
    private string hash = "";
    
    
    List<Move> Moves = new List<Move>()
    {
        new Move { Name = "Rock" },
        new Move { Name = "Paper" },
        new Move { Name = "Scissors" }
    };

    private List<string> names = new List<string>();

    protected override async Task OnInitializedAsync()
    {
        names = await HttpClient.GetFromJsonAsync<List<string>>("data/names.json") ?? new();
        StartRound();
    }

    Random random = new Random();
    private void AddRandomMove()
    {
        var freeMoves = names.Where(x => !Moves.Any(y => y.Name == x)).ToList();
        if (freeMoves.Count == 0)
            return;
        Moves.Add(new Move { Name = freeMoves.ElementAt(random.Next(freeMoves.Count)) });
        StartRound();
    }

    public bool IsValidQuantity(int quantity)
    {
        if (quantity % 2 == 0 || quantity < GameRules.MinMoves)
            return false;
        return true;
    }

    private void Play(int playerIndex)
    {
        result = GameRules.Decide(playerIndex, computerIndex, Moves.Count);
    }

    private void StartRound()
    {
        computerIndex = random.Next(Moves.Count);
        key = RandomNumberGenerator.GetBytes(32);
        byte[] data = Encoding.UTF8.GetBytes(Moves[computerIndex].Name);
        hash = Convert.ToHexString(HMACSHA256.HashData(key, data));
    }
    
    private void RestartRound()
    {
        result = null;
        StartRound();
    }
}
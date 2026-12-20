using System.Net.Http.Json;

namespace WhatBeatsWhat.Game;

public class GameSettings
{
    Random random = new Random();
    
    public List<Move> Moves = new List<Move>()
    {
        new Move { Name = "Rock" },
        new Move { Name = "Paper" },
        new Move { Name = "Scissors" }
    };
    public List<string> Names;
    
    public async Task LoadNamesAsync(HttpClient http)
    {
        Names = await http.GetFromJsonAsync<List<string>>("data/additionalNames.json") ?? new();
    }
    
    
    public static bool IsValidQuantity(int quantity)
    {
        if (quantity % 2 == 0 || quantity < GameRules.MinMoves)
            return false;
        return true;
    }
}
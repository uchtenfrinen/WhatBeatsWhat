using Microsoft.AspNetCore.Components;
using WhatBeatsWhat.Game;

namespace WhatBeatsWhat.Pages;

public partial class Settings
{
    [Inject] private GameSettings GameConfig { get; set; } = default!;
    [Inject] private HttpClient Http { get; set; } = default!;
    
    private int dragIndex = -1;

    protected override async Task OnInitializedAsync()
    {
        if (GameConfig.Names.Count == 0)
            await GameConfig.LoadNamesAsync(Http);
    }

    private void Drop(int targetIndex)
    {
        if (dragIndex < 0 || dragIndex == targetIndex)
            return;
        var move = GameConfig.Moves[dragIndex];
        GameConfig.Moves.RemoveAt(dragIndex);
        GameConfig.Moves.Insert(targetIndex, move);
        dragIndex = -1;
    }

    private void RemoveMove(int index)
    {
        GameConfig.Moves.RemoveAt(index);
    }
}
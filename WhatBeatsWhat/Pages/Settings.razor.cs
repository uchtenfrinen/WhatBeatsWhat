using Microsoft.AspNetCore.Components;
using WhatBeatsWhat.Game;

namespace WhatBeatsWhat.Pages;

public partial class Settings
{
    [Inject] private GameSettings GameConfig { get; set; } = default!;
    [Inject] private HttpClient Http { get; set; } = default!;
    
    Random random = new();
    
    private int dragIndex = -1;
    private List<Move> DraftMoves = new();

    protected override async Task OnInitializedAsync()
    {
        if (GameConfig.Names.Count == 0)
            await GameConfig.LoadNamesAsync(Http);
        DraftMoves = GameConfig.Moves.Select(x => new Move 
            {
                Name = x.Name
            })
            .ToList();
    }

    private void Drop(int targetIndex)
    {
        if (dragIndex < 0 || dragIndex == targetIndex)
            return;
        var move = DraftMoves[dragIndex];
        DraftMoves.RemoveAt(dragIndex);
        DraftMoves.Insert(targetIndex, move);
        dragIndex = -1;
        SyncDraft();
    }

    private void RemoveMove(int index)
    {
        DraftMoves.RemoveAt(index);
        SyncDraft();
    }
    
    private void SyncDraft()
    {
        if (!GameSettings.IsValidQuantity(DraftMoves.Count))
            return;
        GameConfig.Moves.Clear();
        GameConfig.Moves.AddRange(DraftMoves.Select(x => new Move
        {
            Name = x.Name
        }));
    }
    
    public void AddRandomMove()
    {
        var freeMoves = GameConfig.Names.Where(x => !DraftMoves.Any(y => y.Name == x)).ToList();
        if (freeMoves.Count == 0)
            return;
        DraftMoves.Add(new Move { Name = freeMoves.ElementAt(random.Next(freeMoves.Count)) });
        SyncDraft();
    }
}
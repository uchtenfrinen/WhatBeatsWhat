namespace WhatBeatsWhat.Game;

public static class GameRules
{
    public const int MinMoves = 3;

    public static GameExodus Decide(int player, int computer, int moves)
    {
        int outcome = (player - computer + moves) % moves;
        GameExodus result = GameExodus.Lose;
        if (outcome == 0)
        {
            result = GameExodus.Draw;
        }
        else if (outcome <= moves / 2)
        {
            result = GameExodus.Win;
        }
        return result;
    }
}
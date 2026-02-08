using UnityEngine;

public enum Difficulty { Easy = 0, Medium = 1, Hard = 2 }

public static class GameSettings
{
    public static Difficulty CurrentDifficulty = Difficulty.Medium;

    // Easy = 4 Colors
    // Medium = 5 Colors
    // Hard = 6 Colors
    public static int GetColorCount()
    {
        switch (CurrentDifficulty)
        {
            case Difficulty.Easy: return 4;
            case Difficulty.Medium: return 5;
            case Difficulty.Hard: return 6;
            default: return 5;
        }
    }
}
using UnityEngine;

public enum Difficulty { Easy = 0, Medium = 1, Hard = 2 }

public static class GameSettings
{
    // Default to Medium
    public static Difficulty CurrentDifficulty = Difficulty.Medium;

    // Helper: How many colors should we use?
    public static int GetColorCount()
    {
        switch (CurrentDifficulty)
        {
            case Difficulty.Easy: return 3;   // Red, Green, Blue
            case Difficulty.Medium: return 4; // + Yellow
            case Difficulty.Hard: return 5;   // + Purple
            default: return 4;
        }
    }

    // Helper: How often should we force a helpful block?
    public static int GetHelperFrequency()
    {
        switch (CurrentDifficulty)
        {
            case Difficulty.Easy: return 2;   // Every 2nd block is helpful
            case Difficulty.Medium: return 5; // Every 5th block is helpful
            case Difficulty.Hard: return 0;   // Never (Good luck!)
            default: return 5;
        }
    }
}
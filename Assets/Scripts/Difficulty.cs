public enum Difficulty
{ 
    Easy,
    Medium,
    Hard,
    Master 
}

public static class DifficultyExtensions
{
    public static int ActorCount(this Difficulty diff) => diff switch
    {
        Difficulty.Easy => 4,
        Difficulty.Medium => 6,
        Difficulty.Hard => 8,
        Difficulty.Master => 10,

    };
}
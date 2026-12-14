namespace TowerDefense;

// Each string is one wave. Each letter is one enemy (W = weak, T = tough, G = giant),
// spawned one per tick in the order written.
public static class Waves
{
    public static readonly string[] All =
    {
        "WWW",
        "WWTT",
        "WTTG",
    };
}

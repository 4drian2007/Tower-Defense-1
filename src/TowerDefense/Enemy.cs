namespace TowerDefense;

// An enemy walks along the lane. Cell 0 is the start (S), enemies spawn at cell 1.
public class Enemy
{
    public char Symbol { get; }   // how it is drawn: W, T or G
    public int Health { get; set; }
    public int Position { get; set; }
    public int BaseDamage { get; } // lives the player loses if it reaches the base
    public int Reward { get; }     // gold the player earns when it is killed

    // Enemies spawn at cell 1, right in front of S, so they are visible from the first frame.
    public Enemy(char symbol, int health, int baseDamage, int reward)
    {
        Symbol = symbol;
        Health = health;
        BaseDamage = baseDamage;
        Reward = reward;
        Position = 1;
    }

    // Returns null if the symbol is not a known enemy type.
    public static Enemy? Create(char symbol) => char.ToUpper(symbol) switch
    {
        'W' => new Enemy('W', health: 1, baseDamage: 1, reward: 1),
        'T' => new Enemy('T', health: 4, baseDamage: 1, reward: 3),
        'G' => new Enemy('G', health: 6, baseDamage: 4, reward: 5),
        _ => null
    };

    public bool IsDead => Health <= 0;

    // One step to the right per tick.
    public void Move() => Position++;
}

namespace TowerDefense;

// An enemy walks along the lane. Cell 0 is the start (S), enemies spawn at cell 1.
public class Enemy
{
    public char Symbol { get; }   // how it is drawn: W, T or G
    public int Health { get; set; }
    public int Position { get; set; }

    // Enemies spawn at cell 1, right in front of S, so they are visible from the first frame.
    public Enemy(char symbol, int health)
    {
        Symbol = symbol;
        Health = health;
        Position = 1;
    }

    public bool IsDead => Health <= 0;

    // One step to the right per tick.
    public void Move() => Position++;
}

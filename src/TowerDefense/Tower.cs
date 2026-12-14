namespace TowerDefense;

// A tower sits in the tower lane, under the path cell with the same position number.
public class Tower
{
    public char Symbol { get; }   // B = bow, C = cannon
    public int Range { get; }     // how many cells away it can hit
    public int Damage { get; }
    public int Cost { get; }
    public int Position { get; }

    public Tower(char symbol, int range, int damage, int cost, int position)
    {
        Symbol = symbol;
        Range = range;
        Damage = damage;
        Cost = cost;
        Position = position;
    }

    // In range = distance between tower column and enemy column is at most Range.
    public bool InRange(Enemy enemy) => Math.Abs(Position - enemy.Position) <= Range;

    // Returns null if the symbol is not a known tower type.
    public static Tower? Create(char symbol, int position) => char.ToUpper(symbol) switch
    {
        'B' => new Tower('B', range: 3, damage: 1, cost: 5, position),
        'C' => new Tower('C', range: 2, damage: 2, cost: 10, position),
        _ => null
    };
}

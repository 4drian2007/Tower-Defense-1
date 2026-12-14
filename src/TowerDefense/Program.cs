using TowerDefense;

const int LaneLength = 13; // cells 0..12. Cell 0 = S (start), last cell = E (end / base)

var enemy = new Enemy('T', 4); // tough enemy for testing: 4 health
var towers = new List<Tower>();

// One tick: place tower -> move -> shoot -> check dead -> draw
while (!enemy.IsDead && enemy.Position < LaneLength - 1)
{
    Draw(enemy, towers);
    AskToPlaceTower(towers);

    enemy.Move();

    foreach (var tower in towers)
    {
        if (!enemy.IsDead && tower.InRange(enemy))
        {
            enemy.Health -= tower.Damage;
            Console.WriteLine($"{tower.Symbol} at {tower.Position} hits {enemy.Symbol} for {tower.Damage} (health left: {Math.Max(enemy.Health, 0)})");
        }
    }
}

if (enemy.IsDead) Console.WriteLine("The enemy was killed!");
else
{
    Draw(enemy, towers);
    Console.WriteLine("The enemy reached the base!");
}

static void Draw(Enemy enemy, List<Tower> towers)
{
    // Path lane
    var path = new char[LaneLength];
    Array.Fill(path, '.');
    path[0] = 'S';
    path[LaneLength - 1] = 'E';
    path[enemy.Position] = enemy.Symbol;
    Console.WriteLine(string.Join(' ', path));

    // Tower lane (same columns as the path, so a tower sits under the cell it guards)
    var slots = new char[LaneLength];
    Array.Fill(slots, '_');
    slots[0] = ' ';
    slots[LaneLength - 1] = ' ';
    foreach (var tower in towers) slots[tower.Position] = tower.Symbol;
    Console.WriteLine(string.Join(' ', slots));
}

static void AskToPlaceTower(List<Tower> towers)
{
    Console.Write("Place a tower (e.g. 'B 5' = bow at column 5) or press Enter to skip: ");
    var input = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(input)) return;

    var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 2 || parts[0].Length != 1 || !int.TryParse(parts[1], out int position))
    {
        Console.WriteLine("Invalid input. Use: <B or C> <column>.");
        return;
    }
    if (position < 1 || position > LaneLength - 2)
    {
        Console.WriteLine($"Column must be between 1 and {LaneLength - 2}.");
        return;
    }
    if (towers.Any(t => t.Position == position))
    {
        Console.WriteLine("That slot is already taken.");
        return;
    }

    var tower = Tower.Create(parts[0][0], position);
    if (tower == null)
    {
        Console.WriteLine("Unknown tower. Use B (bow) or C (cannon).");
        return;
    }
    towers.Add(tower);
}

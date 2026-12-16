using TowerDefense;

const int LaneLength = 13; // cells 0..12. Cell 0 = S (start), last cell = E (end / base)

var towers = new List<Tower>();
var enemies = new List<Enemy>();
int lives = 5;
int gold = 5;

Legend.Show(lives, gold);
Console.WriteLine();
Console.Write("Press Enter to start...");
Console.ReadLine();

for (int wave = 0; wave < Waves.All.Length; wave++)
{
    Console.WriteLine();
    Console.WriteLine($"=== WAVE {wave + 1} of {Waves.All.Length} ===");
    var toSpawn = new Queue<char>(Waves.All[wave]);

    // The wave lasts until everything has spawned and nothing is left on the lane.
    while (toSpawn.Count > 0 || enemies.Count > 0)
    {
        // 1. Spawn one enemy
        if (toSpawn.Count > 0) enemies.Add(Enemy.Create(toSpawn.Dequeue())!);

        // 2. Draw and let the player place a tower
        Console.WriteLine();
        Console.WriteLine($"Lives: {lives}   Gold: {gold}");
        Draw(enemies, towers);
        AskToPlaceTower(towers, ref gold);

        // 3. Move enemies
        foreach (var enemy in enemies) enemy.Move();

        // 4. Towers shoot: each tower hits the enemy closest to the base within range
        foreach (var tower in towers)
        {
            var target = enemies
                .Where(e => !e.IsDead && tower.InRange(e))
                .OrderByDescending(e => e.Position)
                .FirstOrDefault();
            if (target == null) continue;

            target.Health -= tower.Damage;
            Console.WriteLine($"{tower.Symbol} at {tower.Position} hits {target.Symbol} at {target.Position} for {tower.Damage} (health left: {Math.Max(target.Health, 0)})");
        }

        // 5. Remove dead enemies and pay the gold
        foreach (var dead in enemies.Where(e => e.IsDead).ToList())
        {
            gold += dead.Reward;
            enemies.Remove(dead);
            Console.WriteLine($"{dead.Symbol} was killed! +{dead.Reward} gold");
        }

        // 6. Enemies that reached the base cost lives
        foreach (var arrived in enemies.Where(e => e.Position >= LaneLength - 1).ToList())
        {
            lives -= arrived.BaseDamage;
            enemies.Remove(arrived);
            Console.WriteLine($"{arrived.Symbol} reached the base! -{arrived.BaseDamage} lives (lives: {Math.Max(lives, 0)})");
        }

        // 7. Lose check
        if (lives <= 0)
        {
            Console.WriteLine("GAME OVER");
            return;
        }
    }
}

Console.WriteLine();
Console.WriteLine("YOU WIN");

static void Draw(List<Enemy> enemies, List<Tower> towers)
{
    // Path lane
    var path = new char[LaneLength];
    Array.Fill(path, '.');
    path[0] = 'S';
    path[LaneLength - 1] = 'E';
    foreach (var enemy in enemies) path[enemy.Position] = enemy.Symbol;
    Console.WriteLine(string.Join(' ', path));

    // Tower lane (same columns as the path, so a tower sits under the cell it guards)
    var slots = new char[LaneLength];
    Array.Fill(slots, '_');
    slots[0] = ' ';
    slots[LaneLength - 1] = ' ';
    foreach (var tower in towers) slots[tower.Position] = tower.Symbol;
    Console.WriteLine(string.Join(' ', slots));
}

static void AskToPlaceTower(List<Tower> towers, ref int gold)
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
    if (gold < tower.Cost)
    {
        Console.WriteLine($"Not enough gold: {tower.Symbol} costs {tower.Cost}, you have {gold}.");
        return;
    }
    gold -= tower.Cost;
    towers.Add(tower);
}

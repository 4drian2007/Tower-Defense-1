namespace TowerDefense;

// The help text shown once before the game starts.
// The numbers are read from Enemy.Create and Tower.Create, so they never go out of date.
public static class Legend
{
    public static void Show(int startLives, int startGold)
    {
        Console.WriteLine("=== TINY TOWER DEFENSE ===");
        Console.WriteLine();
        Console.WriteLine($"Stop the enemies walking from S to your base E. Survive all {Waves.All.Length} waves to win.");
        Console.WriteLine($"You start with {startLives} lives and {startGold} gold. At 0 lives it is GAME OVER.");

        Console.WriteLine();
        Console.WriteLine("ENEMIES (top row)");
        ShowEnemy('W', "Weak");
        ShowEnemy('T', "Tough");
        ShowEnemy('G', "Giant");

        Console.WriteLine();
        Console.WriteLine("TOWERS (bottom row)");
        ShowTower('B', "Bow");
        ShowTower('C', "Cannon");
        Console.WriteLine("Range counts columns to the LEFT and to the RIGHT of the tower.");
        Console.WriteLine("Each tower shoots once per turn, at the enemy closest to your base.");

        Console.WriteLine();
        Console.WriteLine("HOW TO PLAY");
        Console.WriteLine("Each turn, type a tower letter and a column (e.g. B 5), or just press Enter to skip.");
        Console.WriteLine("Columns go from 1 (next to S) to 11 (next to E). One tower per turn.");
    }

    private static void ShowEnemy(char symbol, string name)
    {
        var enemy = Enemy.Create(symbol)!;
        Console.WriteLine($"  {symbol}  {name,-6}  health {enemy.Health}, base damage {enemy.BaseDamage}, gives {enemy.Reward} gold");
    }

    private static void ShowTower(char symbol, string name)
    {
        var tower = Tower.Create(symbol, position: 0)!; // position does not matter here
        Console.WriteLine($"  {symbol}  {name,-6}  costs {tower.Cost} gold, damage {tower.Damage}, range {tower.Range}");
    }
}

using TowerDefense;

const int LaneLength = 13; // cells 0..12. Cell 0 = S (start), last cell = E (end / base)

var enemy = new Enemy('W', 1);

while (enemy.Position < LaneLength - 1)
{
    Draw(enemy);
    Console.WriteLine("Press Enter for the next tick...");
    Console.ReadLine();
    enemy.Move();
}

Console.WriteLine("The enemy reached the base!");

static void Draw(Enemy enemy)
{
    var cells = new char[LaneLength];
    Array.Fill(cells, '.');
    cells[0] = 'S';
    cells[LaneLength - 1] = 'E';
    cells[enemy.Position] = enemy.Symbol;
    Console.WriteLine(string.Join(' ', cells));
}

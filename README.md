# Tiny Tower Defense (in the console)

A very small tower defense game that runs in a text window, written in C# (.NET).

Enemies walk along a single lane from the start `S` to your base `E`. Under the lane there is a second row of slots where you place towers. Towers shoot enemies in range every tick. If an enemy reaches the base you lose lives. Survive all 3 waves to win.

## How to run

You need the [.NET SDK](https://dotnet.microsoft.com/download) (developed with .NET 10).

```
cd src/TowerDefense
dotnet run
```

The game first shows a short legend (enemies, towers and controls). Press Enter to start. After that it advances **one tick each time you press Enter**.

## Run the tests

From the repository root:

```
dotnet test tests/TowerDefense.Tests
```

There are 3 small tests: tower damage and range, an enemy walking to the base, and the waves data.

## How to play

Each tick you see the lane, your lives and your gold, and the game asks you to place a tower:

- Type a tower letter and a column, for example `B 5` = bow at column 5, then press Enter.
- Or press Enter alone to skip placing a tower.
- Columns go from 1 to 11 (column 0 is `S`, column 12 is `E`). Each slot holds one tower.

You start with **5 lives** and **5 gold**.

### Towers

| Letter | Name | Cost | Damage | Range |
|---|---|---|---|---|
| `B` | Bow | 5 gold | 1 | 3 cells |
| `C` | Cannon | 10 gold | 2 | 2 cells |

A tower hits an enemy if the distance between their columns is at most its range. Each tower fires once per tick, at the enemy closest to the base.

### Enemies

| Letter | Name | Health | Lives taken at the base | Gold when killed |
|---|---|---|---|---|
| `W` | Weak | 1 | 1 | 1 |
| `T` | Tough | 4 | 1 | 3 |
| `G` | Giant | 6 | 4 | 5 |

### Waves

| Wave | Enemies |
|---|---|
| 1 | `WWW` |
| 2 | `WWTT` |
| 3 | `WTTG` |

One enemy spawns per tick. You win by clearing all 3 waves (`YOU WIN`). You lose when your lives reach 0 (`GAME OVER`).

## What happens in one tick

1. Spawn the next enemy of the wave (if any are left).
2. Draw the lane, lives and gold, and let the player place a tower.
3. Move every enemy one cell to the right.
4. Every tower shoots the enemy closest to the base within its range.
5. Remove dead enemies and give their gold.
6. Enemies that reached the base are removed and cost lives.
7. If lives are 0, print `GAME OVER`.

## Example output

```
=== WAVE 1 of 3 ===

Lives: 5   Gold: 5
S W . . . . . . . . . . E
  _ _ _ _ _ _ _ _ _ _ _
> B 5          <- typed by the player
B at 5 hits W at 2 for 1 (health left: 0)
W was killed! +1 gold

Lives: 5   Gold: 1
S W . . . . . . . . . . E
  _ _ _ _ B _ _ _ _ _ _
> (Enter)
...
```

A run with no towers ends like this:

```
W reached the base! -1 lives (lives: 0)
GAME OVER
```

## Project layout

```
src/TowerDefense/
  Program.cs   the game loop, drawing and tower placement
  Enemy.cs     enemy stats and movement (W, T, G)
  Tower.cs     tower stats, cost and range check (B, C)
  Waves.cs     the list of waves
  Legend.cs    the help text shown before the game starts
tests/TowerDefense.Tests/
  GameTests.cs unit tests (xUnit)
```

Numbers for enemies and towers are in `Enemy.Create` and `Tower.Create`, and the waves are in `Waves.cs`.

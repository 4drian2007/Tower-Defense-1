using TowerDefense;

namespace TowerDefense.Tests;

public class GameTests
{
    // Tower damage: a bow hits an enemy within range, and the damage kills a weak enemy.
    [Fact]
    public void Bow_DamagesEnemyInRange_AndKillsWeakEnemy()
    {
        var bow = Tower.Create('B', position: 5)!;
        var weak = Enemy.Create('W')!;   // 1 health, spawns at cell 1
        weak.Position = 2;               // distance 3 from the bow = exactly in range

        Assert.True(bow.InRange(weak));
        weak.Health -= bow.Damage;
        Assert.True(weak.IsDead);

        weak.Position = 1;               // distance 4 = out of range
        Assert.False(bow.InRange(weak));
    }

    // Enemy reaching the goal: walking along the 13-cell lane ends at the last cell (E).
    [Fact]
    public void Enemy_WalksFromSpawnToTheBase_InElevenTicks()
    {
        const int lastCell = 12;         // LaneLength (13) - 1
        var giant = Enemy.Create('G')!;
        int ticks = 0;

        while (giant.Position < lastCell)
        {
            giant.Move();
            ticks++;
        }

        Assert.Equal(11, ticks);
        Assert.Equal(4, giant.BaseDamage);   // a giant that arrives costs 4 lives
    }

    // Wave spawning: every letter of every wave becomes a valid enemy, and there are 3 waves.
    [Fact]
    public void Waves_AreThree_AndEveryLetterCreatesAnEnemy()
    {
        Assert.Equal(3, Waves.All.Length);

        foreach (var wave in Waves.All)
            foreach (var letter in wave)
                Assert.NotNull(Enemy.Create(letter));
    }
}

using UnityEngine;

/// <summary>
/// 通常ショットを発射するクラス。
/// </summary>
public class ShooterNormal : IShootable
{
    Vector2 velocity = 10 * Vector2.right;

    public void Shoot(IBulletSpawner spawner, Vector2 position)
    {
        var bullets = spawner.SpawnBullets(1);
        bullets[0].SetPositionAndVelocity(position, velocity);
    }
}

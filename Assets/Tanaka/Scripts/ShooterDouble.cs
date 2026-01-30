using UnityEngine;

public class ShooterDouble : IShootable
{
    static Vector2 shotVelocity = 10 * Vector2.right;
    static float margin = 0.25f;

    public void Shoot(IBulletSpawner spawner, Vector2 position)
    {
        var bullets = spawner.SpawnBullets(2);
        bullets[0].SetPositionAndVelocity(position + margin * Vector2.up, shotVelocity);
        bullets[1].SetPositionAndVelocity(position + margin * Vector2.down, shotVelocity);
    }
}

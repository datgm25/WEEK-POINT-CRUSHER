using UnityEngine;

public class ShooterWide : IShootable
{
    static float LaunchSpeed => 10;

    int wideShotCount;
    float spreadAngle;

    /// <summary>
    /// ワイドショットを撃つ機能を生成する。
    /// </summary>
    /// <param name="shotCount">弾の数</param>
    /// <param name="angle">1つ1つの弾の間の度数</param>
    public ShooterWide(int shotCount, float angle)
    {
        wideShotCount = shotCount;
        spreadAngle = angle;
    }

    public void Shoot(IBulletSpawner spawner, Vector2 position)
    {
        // 複数の弾を発射するための中心角を計算
        float startAngle = -spreadAngle * (wideShotCount - 1) / 2f;
        var bullets = spawner.SpawnBullets(wideShotCount);

        for (int i = 0; i < wideShotCount; i++)
        {
            // 現在の弾の回転角度を計算 (例: 3発、10度拡散なら -10度, 0度, +10度)
            float currentAngle = startAngle + i * spreadAngle;

            // 弾の回転をFirePointから計算
            Quaternion rotation = Quaternion.Euler(0, 0, currentAngle);

            // 弾を生成
            bullets[i].SetPositionAndVelocity(position, LaunchSpeed * (rotation * Vector2.right));
        }
    }
}


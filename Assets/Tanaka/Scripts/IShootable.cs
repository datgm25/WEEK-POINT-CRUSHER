using UnityEngine;

public interface IShootable
{
    /// <summary>
    /// positionの場所から弾を発射する。
    /// </summary>
    /// <param name="spawner">弾を生成する機能</param>
    /// <param name="position">弾を発射する座標</param>
    void Shoot(IBulletSpawner spawner, Vector2 position);
}

using UnityEngine;

public interface IBulletSpawner
{
    /// <summary>
    /// 弾のオブジェクトを、指定の個数返す。
    /// </summary>
    /// <param name="spawnCount">個数</param>
    /// <returns>生成したオブジェクトの配列</returns>
    Bullet[] SpawnBullets(int spawnCount);
}

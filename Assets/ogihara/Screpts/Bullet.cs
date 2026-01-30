using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float destroySeconds = 3;

    /// <summary>
    /// 速度を受け取って、設定する。
    /// </summary>
    /// <param name="position">生成座標</param>
    /// <param name="velocity">設定する速度</param>
    public void SetPositionAndVelocity(Vector2 position, Vector2 velocity)
    {
        transform.position = position;
        var rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = velocity;

        Destroy(gameObject, destroySeconds );
    }


    //球が壁に当たったら消える
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}

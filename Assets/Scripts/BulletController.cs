using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;


public class BulletController : MonoBehaviour
{
    Rigidbody rb;
    public float   range;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb) rb = gameObject.AddComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.isKinematic = false;
    }

    public void Shoot(Vector3 impulse) //弾を発射
    {
        rb.velocity = Vector3.zero;
        rb.AddForce(impulse, ForceMode.Impulse);
    }
    void OnCollisionEnter(Collision c)
    {
        // ★ 子Colliderに当たっても拾えるようにする
        var tg = c.collider.GetComponentInParent<Target>();

        // 1) 点数（Targetがある時だけ）
        if (tg != null && ScoreManager.I != null)
        {
            ScoreManager.I.Add(tg.pointValue);
        }

        // 2) トロッコ処理（Tagは当たった相手で見る）
        if (c.collider.CompareTag("Trolley") || c.collider.CompareTag("TrolleyTarget"))
        {
            var cart = c.collider.GetComponentInParent<CinemachineDollyCart>();
            if (cart != null) Destroy(cart);

            var hitRb = c.collider.GetComponentInParent<Rigidbody>();
            if (hitRb != null)
            {
                float x = Random.Range(-range, range);
                float y = Random.Range(-range, range);
                float z = Random.Range(0, range);
                hitRb.AddForce(new Vector3(x, y, z), ForceMode.Impulse);
            }

            if (tg != null) tg.DestroyTarget();
        }
        else
        {
            // 3) 的を倒す（TargetToppleがある時だけ）
            var topple = c.collider.GetComponentInParent<TargetTopple>();
            if (topple != null)
            {
                var cp = c.GetContact(0);
                Vector3 dir = rb.velocity.sqrMagnitude > 0.01f ? rb.velocity.normalized : -cp.normal;
                topple.ApplyHit(cp.point, dir);
            }
        }

        Destroy(gameObject);
    }


}

//弾が発射されて当たったら当たり判定を与えて

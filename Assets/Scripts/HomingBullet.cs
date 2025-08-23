using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomingBullet : MonoBehaviour
{
    public float speed = 20f;
    public float rotateSpeed = 200f;
    public float lifetime = 5f;

    private Transform target;

    // ターゲット設定時にnullチェック
    public void SetTarget(Transform newTarget)
    {
        if (newTarget != null) // 新しいターゲットがnullでないかチェック
        {
            target = newTarget;
            Destroy(gameObject, lifetime); // 一定時間後に消滅
        }
        else
        {
            Destroy(gameObject); // ターゲットがnullの場合、自分を削除
        }
    }

    void Update()
    {
        // ターゲットがnullの場合は弾を破壊
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // ターゲットがいる場合、方向を計算して追尾
        Vector3 direction = (target.position - transform.position).normalized;

        // 回転量を計算
        Vector3 rotateAmount = Vector3.Cross(transform.forward, direction);
        transform.Rotate(rotateAmount * rotateSpeed * Time.deltaTime);

        // 進行方向に向かって移動
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}

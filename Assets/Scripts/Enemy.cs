using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float nowPosi;
    public float radius = 0.5f;

    private Renderer rend;
    private Color originalColor;

    IEnumerator FlashRed()
    {
        rend.material.color = Color.red;
        yield return new WaitForSeconds(1f);
        rend.material.color = originalColor;
    }

    void Start()
    {
        // Renderer を取得（マテリアルの色変更に必要）
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color; // 初期色を保存
    }

    void Update()
    {
        // 上下に動くアニメーション
        transform.position = new Vector3(
            transform.position.x,
            nowPosi + Mathf.PingPong(Time.time / 3, 0.3f),
            transform.position.z
        );

        // 弾との距離判定
        foreach (GameObject bullet in GameObject.FindGameObjectsWithTag("Bullet"))
        {
            float distance = Vector3.Distance(transform.position, bullet.transform.position);
            if (distance < radius)
            {
                // 弾を破壊
                Destroy(bullet);

                // 色を赤に変更
                rend.material.color = Color.red;
            }
        }
    }
}

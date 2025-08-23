using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float rotationSpeed = 60f;

    public Transform firePoint;
    public GameObject homingBulletPrefab;

    private List<Transform> lockedOnTargets = new List<Transform>();
    private bool isLocking = false;

    void Update()
    {
        HandleMovement();
        HandleLockOn();
    }

    void HandleMovement()
    {
        // 上下旋回（X軸回転）
        float pitch = Input.GetAxis("Vertical"); // ↑↓キー
        transform.Rotate(pitch * -rotationSpeed * Time.deltaTime, 0f, 0f);

        // 左右旋回（Y軸回転）
        float yaw = Input.GetAxis("Horizontal"); // ←→キー
        transform.Rotate(0f, yaw * rotationSpeed * Time.deltaTime, 0f);

        // 前進・後退（W/S）
        if (Input.GetKey(KeyCode.W))
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S))
            transform.position -= transform.forward * moveSpeed * Time.deltaTime;
    }

    void HandleLockOn()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            isLocking = true;
        }

        if (Input.GetKey(KeyCode.Z) && isLocking)
        {
            UpdateLockOnTargets();
        }

        if (Input.GetKeyUp(KeyCode.Z))
        {
            FireHomingMissiles();
            lockedOnTargets.Clear();
            isLocking = false;
        }
    }

    void UpdateLockOnTargets()
    {
        lockedOnTargets.Clear();

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)  // Nullチェックを追加
            {
                Vector3 dirToEnemy = enemy.transform.position - transform.position;
                float angle = Vector3.Angle(transform.forward, dirToEnemy);

                // 前方30度以内、距離50以内の敵のみロックオン
                if (angle < 30f && dirToEnemy.magnitude < 50f)
                {
                    lockedOnTargets.Add(enemy.transform);
                }
            }
        }
    }


    void FireHomingMissiles()
    {
        for (int i = 0; i < lockedOnTargets.Count; i++)
        {
            Transform target = lockedOnTargets[i];

            // 発射位置を左右に少しずらす
            Vector3 offset = transform.right * (i - lockedOnTargets.Count / 2f) * 0.5f;
            Vector3 spawnPos = firePoint.position + offset;

            GameObject bullet = Instantiate(homingBulletPrefab, spawnPos, Quaternion.identity);
            HomingBullet homing = bullet.GetComponent<HomingBullet>();
            homing.SetTarget(target);
        }
    }
}

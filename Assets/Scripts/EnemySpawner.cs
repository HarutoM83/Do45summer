using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public Transform player;
    public GameObject enemyPrefab;
    public float spawnDistance = 10f;
    public float spawnRadius = 5f;

    public int maxEnemies = 10; // 出現上限数
    private List<GameObject> spawnedEnemies = new List<GameObject>(); // 出現中の敵リスト

    public void SpawnEnemy()
    {
        // 上限に達している場合はスポーンしない
        CleanupDestroyedEnemies(); // 先にリストを整理
        if (spawnedEnemies.Count >= maxEnemies)
        {
            return;
        }

        Vector3 forward = new Vector3(player.forward.x, 0, player.forward.z).normalized;
        Vector3 basePoint = player.position + forward * spawnDistance;

        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 offset = new Vector3(randomCircle.x, 0, randomCircle.y);

        Vector3 spawnPosition = basePoint + offset;

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        spawnedEnemies.Add(enemy);
    }
    // 破壊された敵をリストから除外
    private void CleanupDestroyedEnemies()
    {
        spawnedEnemies.RemoveAll(enemy => enemy == null);
    }
}

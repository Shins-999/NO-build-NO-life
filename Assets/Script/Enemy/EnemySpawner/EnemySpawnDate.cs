using UnityEngine;

[System.Serializable]
public class EnemySpawnData
{
    public GameObject enemyPrefab;
    public int spawnCount;
    public float spawnInterval;
    public int spawnAmountPerSpawn;
    public bool spawnOnStart;
    [Range(0f, 1f)]
    public float spawnProbability = 1f;

    private float timer = 0f;
    public int spawnedCount = 0;
    public int maxAlive;

    // --- 改善点: プレフィックスの追加と初期化メソッド ---

    // EnemySpawnData.ResetTimer: タイマーリセット
    public void ResetTimer()
    {
        timer = 0f;
        // Debug.Log("EnemySpawnData.ResetTimer: タイマーリセット"); // デバッグ用ログ
    }

    // EnemySpawnData.CanSpawn: スポーン可能かチェック
    public bool CanSpawn()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval && Random.value <= spawnProbability)
        {
            ResetTimer();
            return true;
        }
        return false;
    }
}
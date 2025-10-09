using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    // --- 改善点: シングルトン化 (オプションだが推奨) ---
    // public static EnemySpawner Instance { get; private set; }
    // private void Awake()
    // {
    //     if (Instance == null)
    //     {
    //         Instance = this;
    //         DontDestroyOnLoad(gameObject); // シーンを跨いで存在させる場合
    //     }
    //     else
    //     {
    //         Destroy(gameObject);
    //     }
    // }

    [System.Serializable]
    public class WaveData
    {
        public List<EnemySpawnData> enemySpawnDataList;
    }

    public List<WaveData> waves = new List<WaveData>();
    private int currentWaveIndex = 0;
    private Camera mainCamera;
    private Dictionary<GameObject, int> currentAliveEnemiesByType = new Dictionary<GameObject, int>();

    public int CurrentWave
    {
        get { return currentWaveIndex + 1; }
        set
        {
            if (value > 0 && value <= waves.Count)
            {
                currentWaveIndex = value - 1;
                SetCurrentWaveData();
            }
            else
            {
                Debug.LogWarning($"EnemySpawner.CurrentWave: 無効なウェーブ番号 {value}"); // デバッグ用ログ
            }
        }
    }

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null) // NULLチェック
        {
            Debug.LogError("EnemySpawner.Start: メインカメラが見つかりません"); // デバッグ用ログ
            enabled = false; // スクリプトを無効化
            return;
        }
        SetCurrentWaveData();
        SpawnOnStartEnemies();
    }

    void Update()
    {
        SpawnEnemiesInWave();
    }

    // EnemySpawner.SpawnOnStartEnemies: 開始時スポーン処理
    void SpawnOnStartEnemies()
    {
        if (waves.Count > 0 && currentWaveIndex < waves.Count)
        {
            foreach (var spawnData in waves[currentWaveIndex].enemySpawnDataList)
            {
                if (spawnData.spawnOnStart && GetCurrentAliveCount(spawnData.enemyPrefab) < spawnData.maxAlive)
                {
                    // spawnAmountPerSpawn の数だけ初期スポーンを試みる
                    for (int i = 0; i < spawnData.spawnAmountPerSpawn; i++)
                    {
                        if (spawnData.spawnedCount < spawnData.spawnCount || spawnData.spawnCount == 0) // spawnCount が 0 なら無限
                        {
                            SpawnEnemy(spawnData.enemyPrefab);
                            spawnData.spawnedCount++;
                        }
                    }
                }
                spawnData.ResetTimer(); // タイマーリセット
            }
        }
        else
        {
            Debug.LogWarning("EnemySpawner.SpawnOnStartEnemies: 設定されたウェーブデータなし"); // デバッグ用ログ
        }
    }

    // EnemySpawner.SpawnEnemiesInWave: ウェーブ中の敵スポーン処理
    public void SpawnEnemiesInWave()
    {
        if (waves.Count == 0 || currentWaveIndex >= waves.Count)
        {
            // Debug.Log("EnemySpawner.SpawnEnemiesInWave: ウェーブ終了またはデータなし"); // デバッグ用ログ
            return;
        }

        WaveData currentWave = waves[currentWaveIndex];
        foreach (var spawnData in currentWave.enemySpawnDataList)
        {
            // spawnCountが0の場合は無限スポーン、それ以外はspawnedCountがspawnCount未満の間
            while ((spawnData.spawnCount == 0 || spawnData.spawnedCount < spawnData.spawnCount) &&
                   GetCurrentAliveCount(spawnData.enemyPrefab) < spawnData.maxAlive)
            {
                if (spawnData.CanSpawn())
                {
                    for (int j = 0; j < spawnData.spawnAmountPerSpawn; j++)
                    {
                        if (GetCurrentAliveCount(spawnData.enemyPrefab) < spawnData.maxAlive)
                        {
                            if (spawnData.spawnCount == 0 || spawnData.spawnedCount < spawnData.spawnCount) // 無限スポーンまたは予定数内
                            {
                                SpawnEnemy(spawnData.enemyPrefab);
                                spawnData.spawnedCount++;
                                Debug.Log($"EnemySpawner.SpawnEnemiesInWave: 敵スポーン {spawnData.enemyPrefab.name} スポーン数 {spawnData.spawnedCount}"); // デバッグ用ログ
                            }
                            else
                            {
                                break; // 予定数に達したら内側のループを抜ける
                            }
                        }
                        else
                        {
                            break; // 最大生存数に達したら内側のループを抜ける
                        }
                    }
                    spawnData.ResetTimer();
                }
                else
                {
                    // スポーン条件を満たさない場合は、次のフレームで再評価するために外側の while ループを抜ける
                    break;
                }
            }
        }
    }

    // EnemySpawner.SpawnEnemy: 敵のインスタンス化と管理
    void SpawnEnemy(GameObject prefabToSpawn)
    {
        if (prefabToSpawn == null) // NULLチェック
        {
            Debug.LogError("EnemySpawner.SpawnEnemy: スポーンする敵プレハブが設定されていません"); // デバッグ用ログ
            return;
        }

        Vector3 spawnPosition = GetRandomEdgePosition();
        GameObject spawnedEnemy = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        Debug.Log($"EnemySpawner.SpawnEnemy: {prefabToSpawn.name} を {spawnPosition} にスポーン"); // デバッグ用ログ

        // 生存数を更新
        currentAliveEnemiesByType[prefabToSpawn] = GetCurrentAliveCount(prefabToSpawn) + 1; // 既存値をインクリメント

        EnemyHealth enemyHealth = spawnedEnemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.OnEnemyDeath += () => DecreaseEnemyCountByType(prefabToSpawn);
        }
        else
        {
            Debug.LogWarning($"EnemySpawner.SpawnEnemy: スポーンされた {prefabToSpawn.name} に EnemyHealth コンポーネントなし"); // デバッグ用ログ
        }
    }

    // EnemySpawner.DecreaseEnemyCountByType: 敵死亡時の生存数減少
    public void DecreaseEnemyCountByType(GameObject enemyPrefab)
    {
        if (enemyPrefab != null && currentAliveEnemiesByType.ContainsKey(enemyPrefab) && currentAliveEnemiesByType[enemyPrefab] > 0)
        {
            currentAliveEnemiesByType[enemyPrefab]--;
            Debug.Log($"EnemySpawner: {enemyPrefab.name} 死亡"); // デバッグ用ログ
        }
        else if (enemyPrefab == null)
        {
            Debug.LogWarning("EnemySpawner.DecreaseEnemyCountByType: Null の敵プレハブが渡されました"); // デバッグ用ログ
        }
    }

    // EnemySpawner.GetCurrentAliveCount: 特定の敵の生存数取得
    int GetCurrentAliveCount(GameObject prefab)
    {
        return currentAliveEnemiesByType.ContainsKey(prefab) ? currentAliveEnemiesByType[prefab] : 0;
    }

    // EnemySpawner.GetRandomEdgePosition: ランダムな画面端の位置取得
    Vector3 GetRandomEdgePosition()
    {
        // --- 改善点: マジックナンバーを定数化 ---
        const float SPAWN_OFFSET = 0.1f; // 画面外に少しずらすオフセット

        int edge = Random.Range(0, 4); // 0:上, 1:下, 2:左, 3:右
        Vector3 viewportPosition = Vector3.zero;

        switch (edge)
        {
            case 0: viewportPosition = new Vector3(Random.Range(0f, 1f), 1f + SPAWN_OFFSET, 0f); break; // 上端
            case 1: viewportPosition = new Vector3(Random.Range(0f, 1f), 0f - SPAWN_OFFSET, 0f); break; // 下端
            case 2: viewportPosition = new Vector3(0f - SPAWN_OFFSET, Random.Range(0f, 1f), 0f); break; // 左端
            case 3: viewportPosition = new Vector3(1f + SPAWN_OFFSET, Random.Range(0f, 1f), 0f); break; // 右端
        }

        // カメラのZ位置を考慮する必要があるため、ワールド座標に変換する際にZ値を調整
        Vector3 worldPosition = mainCamera.ViewportToWorldPoint(viewportPosition);
        worldPosition.z = 0; // 2DゲームなのでZは0にする
        return worldPosition;
    }

    // EnemySpawner.SetCurrentWaveData: 現在のウェーブデータ設定
    void SetCurrentWaveData()
    {
        // このメソッドは CurrentWave プロパティから呼ばれますが、
        // 現状では特に処理がないため、必要に応じて処理を追加してください。
        // 例えば、次のウェーブが開始される際の初期化処理など。
    }

    // EnemySpawner.ResetSpawner: スポナーのリセット
    public void ResetSpawner()
    {
        currentWaveIndex = 0;
        foreach (var waveData in waves)
        {
            foreach (var spawnData in waveData.enemySpawnDataList)
            {
                spawnData.spawnedCount = 0;
                spawnData.ResetTimer();
            }
        }
        currentAliveEnemiesByType.Clear(); // 生存敵のカウントもリセット
        // 必要に応じて、シーンに残っている敵を削除する処理などを追加
        // 例: GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy"); foreach (var enemy in enemies) Destroy(enemy);
        Debug.Log("EnemySpawner.ResetSpawner: スポナーの状態をリセット"); // デバッグ用ログ
    }
}
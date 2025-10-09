using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHp = 10;
    private float currentHp;

    private float flashDuration = 0.2f;
    private float flashTimer = 0f;
    public float fadeOutTime = 1f;
    private float fadeOutTimer = 0f;
    private bool isFlashing = false;
    private bool isDying = false;
    private Color originalColor;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private PlayerStatsManager playerStats; // PlayerStats -> PlayerStatsManager に変更

    public GameObject criticalHitEffectPrefab;
    // private GameObject effectInstance; // 未使用なので削除
    public float criticalEffectDuration = 0.5f;
    public event System.Action OnEnemyDeath;

    // --- 改善点: Start メソッドの最適化と PlayerStatsManager の参照 ---
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError($"EnemyHealth.Start: {gameObject.name} に SpriteRenderer がアタッチされていません"); // デバッグ用ログ
            enabled = false;
            return;
        }
        originalColor = spriteRenderer.color;

        rb = GetComponent<Rigidbody2D>(); // Rigidbody2D は必ずしも必要ではないため、null チェックは TakeDamage や Die で行う

        // PlayerStatsManager をシングルトン経由で取得
        playerStats = PlayerStatsManager.instance;
        if (playerStats == null)
        {
            Debug.LogError("EnemyHealth.Start: PlayerStatsManager.instance が見つかりません"); // デバッグ用ログ
            enabled = false;
            return;
        }

        currentHp = maxHp;
    }

    void Update()
    {
        if (isFlashing)
        {
            flashTimer += Time.deltaTime;
            if (flashTimer >= flashDuration)
            {
                spriteRenderer.color = originalColor;
                isFlashing = false;
            }
        }

        if (isDying)
        {
            fadeOutTimer += Time.deltaTime;
            // spriteRenderer の null チェックは既に Start で行われているため不要だが、念のため残す
            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = 1f - (fadeOutTimer / fadeOutTime);
                spriteRenderer.color = color;
                if (fadeOutTimer >= fadeOutTime)
                {
                    // OnEnemyDeath イベントを発火させる
                    OnEnemyDeath?.Invoke();
                    Destroy(gameObject);
                }
            }
        }
    }

    // EnemyHealth.TakeDamage: ダメージ処理
    public void TakeDamage(float damage, DamageType damageType)
    {
        if (isDying) return;

        float finalDamage = damage;

        if (playerStats != null) // PlayerStatsManager が null でないことを確認
        {
            bool isCritical = false;
            if (Random.value < playerStats.CriticalRate)
            {
                finalDamage *= playerStats.CriticalDamageBonus;
                isCritical = true;
                Debug.Log("EnemyHealth.TakeDamage: クリティカルヒット！"); // デバッグ用ログ
            }

            currentHp -= finalDamage;
            Debug.Log($"EnemyHealth.TakeDamage: {gameObject.name} が {finalDamage} のダメージ 残りHP: {currentHp}"); // デバッグ用ログ

            if (isCritical && criticalHitEffectPrefab != null)
            {
                GameObject effectInstance = Instantiate(criticalHitEffectPrefab, transform.position, Quaternion.identity);
                Destroy(effectInstance, criticalEffectDuration);
                Debug.Log("EnemyHealth.TakeDamage: クリティカルエフェクト生成"); // デバッグ用ログ
            }
        }
        else
        {
            // playerStats が null の場合でも最小限のダメージ計算は行う
            currentHp -= finalDamage;
            Debug.LogWarning("EnemyHealth.TakeDamage: PlayerStatsManager が見つからないため、基本ダメージで処理"); // デバッグ用ログ
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor * 0.7f; // 元の色の明るさの何%かを引くにする (調整可能) 例: 0.7f
            isFlashing = true;
            flashTimer = 0f;
        }

        if (currentHp <= 0)
        {
            Die();
        }
    }

    // EnemyHealth.Die: 死亡処理
    void Die()
    {
        if (isDying) return; // 二重呼び出し防止
        isDying = true;
        Debug.Log($"EnemyHealth.Die: {gameObject.name} 死亡"); // デバッグ用ログ

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f; // 重力も0にする
        }
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        EnemyMovement enemyMovement = GetComponent<EnemyMovement>();
        if (enemyMovement != null)
        {
            enemyMovement.enabled = false; // コンポーネントを無効化する方が良い
            // enemyMovement.moveSpeed = 0f; // enabled = false で十分
        }
        else
        {
            Debug.LogWarning("EnemyHealth.Die: EnemyMovement コンポーネントが見つかりませんでした"); // デバッグ用ログ
        }

        // EnemySpawnerへの通知は、fadeOutTimerが完了し、Destroyする直前に行うべき
        // これにより、完全に敵が消滅した時点でカウントが減る
        // この処理をここに置くと、敵が透明になり始めた瞬間にカウントが減ってしまう
        // OnEnemyDeath イベントを使うことで、EnemySpawner 側で購読して適切に処理できる
        // ↓ 削除または移動
        // EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        // if (spawner != null) // NULLチェック追加
        // {
        //     spawner.DecreaseEnemyCountByType(gameObject); // EnemySpawner に通知
        // }
    }
}
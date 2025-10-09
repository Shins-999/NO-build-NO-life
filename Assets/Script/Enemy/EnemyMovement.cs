using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Transform playerTransform;
    private Rigidbody2D rb;
    public float pushForceToPlayer = 3f;
    public float pushForceToSelf = 2f;

    // --- 改善点: Start メソッドの Player 参照最適化と Debug.Log ---
    void Start()
    {
        // Player オブジェクトはタグで取得するより、BattleManager などから参照を渡す方が堅牢
        // もしくは、PlayerTransform を Inspector で設定できるようにする
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogError("EnemyMovement.Start: Playerタグを持つオブジェクトが見つかりません"); // デバッグ用ログ
            enabled = false;
        }

        rb = GetComponent<Rigidbody2D>();
        if (rb == null) // Rigidbody2D の NULL チェック
        {
            Debug.LogError("EnemyMovement.Start: Rigidbody2D コンポーネントが見つかりません"); // デバッグ用ログ
            enabled = false;
        }
    }

    void FixedUpdate()
    {
        if (playerTransform != null)
        {
            Vector2 direction = (playerTransform.position - transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            // playerTransform が null の場合、敵は動かない
            rb.linearVelocity = Vector2.zero;
        }
    }

    // EnemyMovement.OnCollisionEnter2D: 衝突処理
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                Vector2 pushDirection = (collision.transform.position - transform.position).normalized;
                playerRb.AddForce(pushDirection * pushForceToPlayer, ForceMode2D.Impulse);
                if (rb != null) // 自身の Rigidbody2D の NULL チェック
                {
                    rb.AddForce(-pushDirection * pushForceToSelf, ForceMode2D.Impulse);
                }
                Debug.Log("EnemyMovement.OnCollisionEnter2D: Player と衝突 力を加算"); // デバッグ用ログ
            }
            else
            {
                Debug.LogWarning("EnemyMovement.OnCollisionEnter2D: Player に Rigidbody2D コンポーネントなし"); // デバッグ用ログ
            }
        }
    }
}
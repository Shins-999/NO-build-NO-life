using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private PlayerHealth playerHealth;
    public float damageInterval = 0.5f; // ダメージを受ける間隔（秒）
    private float lastDamageTime = -Mathf.Infinity; // 最後にダメージを受けた時間

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth スクリプトがプレイヤーにアタッチされていません！");
            enabled = false;
        }
    }

    void OnTriggerStay2D(Collider2D other) // 接触している間、継続的に呼ばれる
    {
        if (other.CompareTag("Enemy"))
        {
            // 無敵時間中でない、かつ、最後にダメージを受けてから一定時間が経過していればダメージ処理
            if (!playerHealth.isInvincible && (Time.time - lastDamageTime > damageInterval))
            {
                float baseDamage = 1f; // または適切な値
                DamageType damageType = DamageType.Physical; // ダメージタイプ (必要に応じて調整)
                float finalDamage = Mathf.Max(1, baseDamage);

                playerHealth.TakeDamage(baseDamage, damageType); // ダメージ量とタイプを指定
                lastDamageTime = Time.time; // 最後にダメージを受けた時間を更新
            }
        }
    }
}
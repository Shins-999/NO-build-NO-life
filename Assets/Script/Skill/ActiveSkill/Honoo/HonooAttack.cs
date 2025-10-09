using UnityEngine;

public class HonooAttack : MonoBehaviour
{
    public string targetTag = "Enemy"; // ダメージを与える対象のタグ
    public float skillDamageMultiplier = 1.0f; // ★スキルダメージ倍率

    // ダメージを与える対象のタグを設定するためのメソッド
    public void SetTargetTag(string tag)
    {
        targetTag = tag;
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag(targetTag))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                // PlayerStatsManager から「スキルダメージ倍率を掛ける前の総合的なダメージベース値」を取得
                float playerOverallDamageBase = PlayerStatsManager.instance.GetPlayerOverallDamageBase(DamageType.Physical);

                // スキルの威力倍率を、PlayerStatsManagerから受け取ったベース攻撃力に掛け合わせる
                float finalDamageToEnemy = skillDamageMultiplier * playerOverallDamageBase;

                // EnemyHealth に最終ダメージとタイプを渡す
                enemyHealth.TakeDamage(finalDamageToEnemy, DamageType.Physical);

                Debug.Log($"ZangekiAttack: {other.name} に {finalDamageToEnemy} ダメージを与えました。 (ベース値: {playerOverallDamageBase}, スキル倍率: {skillDamageMultiplier})");

                Destroy(gameObject);
                return;
            }
        }
        if (!other.CompareTag(targetTag) && !other.CompareTag("Player") && !other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
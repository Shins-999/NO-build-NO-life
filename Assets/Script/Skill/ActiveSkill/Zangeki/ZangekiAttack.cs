using UnityEngine;
using System.Collections.Generic;

public class ZangekiAttack : MonoBehaviour
{
    public float skillDamageMultiplier = 1.0f; // スキルダメージ倍率
    public string targetTag = "Enemy"; // ダメージを与える対象のタグ

    [Header("Critical Effect")]
    public GameObject criticalHitEffectPrefab;
    public float effectDuration = 0.5f;

    private List<GameObject> hitEnemies = new List<GameObject>(); // ダメージを与えた敵を保存するリスト

    // ZangekiScript からターゲットタグを設定するためのメソッド (不要なら削除可)
    public void SetTargetTag(string tag)
    {
        targetTag = tag;
    }

    // 斬撃が生成されるたびにヒットリストをクリアする（必要な場合）
    public void ResetHitEnemies()
    {
        hitEnemies.Clear();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag(targetTag)) // エネミータグを持っているか確認
        {
            if (!hitEnemies.Contains(other.gameObject)) // まだダメージを与えていない敵か確認
            {
                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>(); // EnemyHealth クラスが存在すると仮定
                if (enemyHealth != null)
                {
                    float playerOverallDamageBase = PlayerStatsManager.instance.GetPlayerOverallDamageBase(DamageType.Physical);
                    float finalDamageToEnemy = playerOverallDamageBase * skillDamageMultiplier;

                    // bool isCritical = UnityEngine.Random.Range(0f, 1f) < PlayerStatsManager.instance.CriticalRate;
                    bool isCritical = UnityEngine.Random.Range(0f, 1f) < 1f;
                    string damageTypeLabel = "通常ダメージ";

                    if (isCritical)
                    {
                        Debug.Log("Zangeki 会心発動");
                        // 会心が発生した場合、最終ダメージに会心ダメージボーナスを乗算
                        finalDamageToEnemy *= (1.0f + PlayerStatsManager.instance.CriticalDamageBonus);
                        damageTypeLabel = "会心ダメージ";

                        if (criticalHitEffectPrefab != null)
                        {
                            // 衝突した座標にエフェクトを生成
                            Vector3 effectPosition = other.transform.position;
                            GameObject effectInstance = Instantiate(criticalHitEffectPrefab, effectPosition, Quaternion.identity);

                            // 一定時間後にエフェクトを消す
                            Destroy(effectInstance, effectDuration);
                        }
                    }

                    enemyHealth.TakeDamage(finalDamageToEnemy, DamageType.Physical);
                    hitEnemies.Add(other.gameObject); // ダメージを与えた敵をリストに追加
                    return;
                }
            }
        }
    }
}
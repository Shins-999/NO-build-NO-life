//---------------------------------------------------------------------
// ファイル名: Honoo.cs (後でFireballScript.csにリネーム推奨)
// 概要: 火球スキルを定義するScriptableObject。ActiveSkillScriptを継承。
// 作成者: shins
// 作成日: 2024/7/19
// 最終更新日: [本日日付]
//---------------------------------------------------------------------
using UnityEngine;

[CreateAssetMenu(fileName = "ActiveSkill_Honoo", menuName = "Active Skill/Honoo")]
public class HonooScript : ActiveSkillScript
{
    [Header("Honoo Specifics")]
    [Tooltip("発射する火球のプレハブ。FireBallAttackコンポーネントがアタッチされている必要があります。")]
    public GameObject fireBallPrefab;
    [Tooltip("火球を自動発射する場合の発射間隔。現在の単発発動では直接使用されません。")]
    public float fireInterval = 1f;
    [Tooltip("火球の移動速度。")]
    public float fireBallSpeed = 10f;

    /// <summary>
    /// スキルがアクティブになった際に一度だけ呼び出される初期化処理。
    /// </summary>
    /// <param name="battleManager">現在のバトルを管理するインスタンス。</param>
    public override void Initialize(BattleManager battleManager)
    {
        // 基底クラスの初期化処理を呼び出すことで、battleManagerが設定される。
        base.Initialize(battleManager);
    }

    /// <summary>
    /// このスキルに対応する攻撃オブジェクト（火球）を生成し、初期設定を行います。
    /// ActiveSkillScript の Execute メソッドから呼び出されます。
    /// </summary>
    /// <param name="invokerTransform">スキルを発動したプレイヤーなどのTransform。</param>
    /// <returns>生成された攻撃オブジェクトのGameObjectインスタンス。敵が見つからなかった場合はnull。</returns>
    protected override GameObject CreateAttackInstance(Transform invokerTransform)
    {
        if (battleManager == null)
        {
            Debug.LogError("Honoo.CreateAttackInstance: BattleManager が null です。");
            return null;
        }

        // 最も近い敵を見つけるロジック
        Transform nearestEnemy = FindNearestEnemy(invokerTransform.position);

        if (nearestEnemy != null)
        {
            // Fireballの生成
            GameObject fireBall = Instantiate(fireBallPrefab, invokerTransform.position, Quaternion.identity);

            // Rigidbody2D の取得と速度設定
            Rigidbody2D rb = fireBall.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // 敵の方向を計算して速度を設定
                Vector2 direction = (nearestEnemy.position - fireBall.transform.position).normalized;
                rb.linearVelocity = direction * fireBallSpeed;

                // 火球の向きを調整（スプライトの初期向きに合わせてオフセットが必要な場合）
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                fireBall.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
            else
            {
                Debug.LogWarning("FireBallPrefab に Rigidbody2D コンポーネントがアタッチされていません。火球が動きません。");
            }

            HonooAttack newHonooAttack = fireBall.GetComponent<HonooAttack>();
            if (newHonooAttack != null)
            {
                newHonooAttack.skillDamageMultiplier = this.skillDamageMultiplier; // ActiveSkillScriptの値を渡す
                newHonooAttack.SetTargetTag("Enemy"); // ターゲットタグを設定
            }
            else
            {
                // ここはnewHonooAttackがnullだった場合の警告
                Debug.LogWarning("HonooScript: FireBallAttack コンポーネントが火球プレハブにアタッチされていません。");
            }

            return fireBall; // 生成した攻撃オブジェクトを返す
        }
        else
        {
            Debug.LogWarning($"{activeSkillName}スキル: 攻撃対象の敵が見つかりませんでした。攻撃オブジェクトは生成されません。");
            return null;
        }
    }

    // ★★★ 修正箇所: このメソッド全体を削除します。 ★★★
    // public override bool CheckCondition(Transform invokerTransform) { ... }

    /// <summary>
    /// 指定された位置から最も近い"Enemy"タグを持つゲームオブジェクトを見つけます。
    /// </summary>
    /// <param name="playerCurrentPosition">検索の基準となる位置。</param>
    /// <returns>最も近い敵のTransform。敵が見つからない場合はnull。</returns>
    private Transform FindNearestEnemy(Vector3 playerCurrentPosition)
    {
        // GameObject.FindGameObjectsWithTag はパフォーマンスコストが高い可能性があります。
        // 多数の敵がいる場合、BattleManager などで敵を管理するリストを使う方が効率的です。
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(playerCurrentPosition, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = enemy.transform;
            }
        }
        return nearest;
    }
}
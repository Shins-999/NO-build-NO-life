//---------------------------------------------------------------------
// ファイル名: ZangekiScript.cs
// 概要: 斬撃スキルを定義するScriptableObject。ActiveSkillScriptを継承。
// 作成者: Shins
// 作成日: 2025/08/05
// 最終更新日: 2025/08/17
//---------------------------------------------------------------------
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ActiveSkill_Zangeki", menuName = "Active Skill/Zangeki")]
public class ZangekiScript : ActiveSkillScript
{
    [Header("Zangeki Specifics")]
    [Tooltip("発射する斬撃のプレハブ。ZangekiAttackコンポーネントがアタッチされている必要があります。")]
    public GameObject attackPrefab;
    [Tooltip("斬撃の移動速度。")]
    public float attackSpeed = 15f;
    [Tooltip("斬撃を自動発射する場合の発射間隔。")]
    public float attackInterval = 2f;
    [Tooltip("斬撃がダメージを与える対象のタグ。通常は 'Enemy'。")]
    public string targetTag = "Enemy";

    /// <summary>
    /// スキルがアクティブになった際に一度だけ呼び出される初期化処理。
    /// </summary>
    /// <param name="battleManager">現在のバトルを管理するインスタンス。</param>
    public override void Initialize(BattleManager battleManager)
    {
        base.Initialize(battleManager);
    }

    /// <summary>
    /// このスキルに対応する攻撃オブジェクト（斬撃）を生成し、初期設定を行います。
    /// ActiveSkillScript の Execute メソッドから呼び出されます。
    /// </summary>
    /// <param name="invokerTransform">スキルを発動したプレイヤーなどのTransform。</param>
    /// <returns>生成された攻撃オブジェクトのGameObjectインスタンス。プレハブが設定されていない場合はnull。</returns>
    protected override GameObject CreateAttackInstance(Transform invokerTransform)
    {
        if (attackPrefab == null)
        {
            Debug.LogError($"{activeSkillName}スキル: Attack Prefab が設定されていません！攻撃オブジェクトを生成できません。");
            return null;
        }

        Vector3 attackSpawnPosition = invokerTransform.position;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        Vector2 attackDirection = (mousePosition - attackSpawnPosition).normalized;
        GameObject attackInstance = Instantiate(attackPrefab, attackSpawnPosition, Quaternion.identity);

        Rigidbody2D rb = attackInstance.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = attackDirection * attackSpeed;
        }
        else
        {
            Debug.LogWarning("Attackprefab に Rigidbody2D コンポーネントがアタッチされていません。");
        }

        float angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg - 90;
        attackInstance.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        ZangekiAttack newZangekiAttack = attackInstance.GetComponent<ZangekiAttack>();
        if (newZangekiAttack != null)
        {
            newZangekiAttack.skillDamageMultiplier = this.skillDamageMultiplier;
            newZangekiAttack.SetTargetTag(targetTag);
            Debug.Log($"{activeSkillName}スキル発動");
        }
        else
        {
            Debug.LogWarning("ZangekiScript.CreateAttackInstance: ZangekiAttack コンポーネントが斬撃プレハブにアタッチされていません！");
        }

        Destroy(attackInstance, 0.35f);

        return attackInstance;
    }
}
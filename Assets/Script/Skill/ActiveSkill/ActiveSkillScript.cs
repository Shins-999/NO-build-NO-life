//---------------------------------------------------------------------
// ファイル名: ActiveSkillScript.cs
// 概要: すべてのアクティブスキルの基底クラス。共通の振る舞いを定義。
// 作成者: Shins
// 作成日: 2025/08/05
// 最終更新日: 2025/8/17
//---------------------------------------------------------------------
using UnityEngine;

public abstract class ActiveSkillScript : ScriptableObject
{
    [Header("基本スキル情報")]
    public string activeSkillName = "New Active Skill";
    public Sprite SkillIcon;
    [TextArea(3, 5)]
    public string skillDescription = "スキル説明文";

    [Header("クールダウン")]
    public float cooldownTime = 5f;
    private float currentCooldown = 0f;

    [Header("スキル固有のダメージ設定")]
    public float skillDamageMultiplier = 1.0f; // ★スキルダメージ倍率 (このスキルに固有の倍率)

    [TextArea] public string activeSkillDescription;

    protected BattleManager battleManager;

    void Awake()
    {
        currentCooldown = 0f; // 初期クールダウンは0
    }

    /// <summary>
    /// スキルが使用可能かチェックします。
    /// </summary>
    /// <returns>クールダウンが終了していればtrue。</returns>
    public bool CanUse()
    {
        return currentCooldown <= 0;
    }

    /// <summary>
    /// スキルのクールダウンを開始します。
    /// </summary>
    public void StartCooldown()
    {
        currentCooldown = cooldownTime;
    }

    /// <summary>
    /// クールダウンタイマーを更新します。
    /// </summary>
    /// <param name="deltaTime">経過時間。</param>
    public void UpdateCooldown(float deltaTime)
    {
        if (currentCooldown > 0)
        {
            currentCooldown -= deltaTime;
            if (currentCooldown < 0)
            {
                currentCooldown = 0;
            }
        }
    }

    //-------------------------------------------------------------
    // 仮想メソッド・抽象メソッド
    //-------------------------------------------------------------

    /// <summary>
    /// スキルの発動条件を満たしているかチェックします。
    /// デフォルトではクールダウン中かどうかのみをチェックします。
    /// </summary>
    /// <param name="invokerTransform">スキルを発動するオブジェクトのTransform。</param>
    /// <returns>発動条件を満たす場合はtrue、それ以外はfalse。</returns>
    public virtual bool CheckCondition(Transform invokerTransform)
    {
        // クールダウンのみを条件とする
        return CanUse();
    }

    /// <summary>
    /// スキルが選択された際にBattleManagerなどから呼び出される初期化処理。
    /// </summary>
    /// <param name="battleManager">現在のバトルを管理するインスタンス。</param>
    public virtual void Initialize(BattleManager battleManager)
    {
        this.battleManager = battleManager;
    }

    /// <summary>
    /// スキルの効果を実行します。
    /// 攻撃オブジェクトの生成と初期化を、各スキル固有のCreateAttackInstanceメソッドに委譲します。
    /// </summary>
    /// <param name="invokerTransform">スキルを発動したオブジェクトのTransform。</param>
    public virtual void Execute(Transform invokerTransform)
    {
        if (invokerTransform == null)
        {
            Debug.LogError($"{activeSkillName}スキル: Invoker Transform がnullです。");
            return;
        }

        // 攻撃オブジェクトの生成と初期化を各スキル固有のメソッドに委譲
        CreateAttackInstance(invokerTransform);
    }

    /// <summary>
    /// スキルに対応する攻撃オブジェクトを生成する抽象メソッド。
    /// 各子クラスで具体的な実装を強制します。
    /// </summary>
    /// <param name="invokerTransform">スキルを発動するオブジェクトのTransform。</param>
    /// <returns>生成された攻撃オブジェクトのGameObject。</returns>
    protected abstract GameObject CreateAttackInstance(Transform invokerTransform);
}
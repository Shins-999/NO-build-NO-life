//---------------------------------------------------------------------
// ファイル名: PlayerSkillManager.cs
// 概要: プレイヤーのアクティブスキルを管理するコンポーネント。
// 作成者: Shins
// 作成日: [本日日付]
// 最終更新日: [本日日付]
//---------------------------------------------------------------------
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// プレイヤーのスキル管理と発動を担当するコンポーネント。
/// </summary>
public class PlayerSkillManager : MonoBehaviour
{
    // Unityエディタから設定できるように、スキルアセットを保持するリストをpublicで宣言
    [Tooltip("プレイヤーが使用できるアクティブスキルのリスト。")]
    public List<ActiveSkillScript> activeSkills;

    // プレイヤーのTransformをキャッシュ
    private Transform playerTransform;

    void Start()
    {
        // アタッチされたゲームオブジェクトのTransformを取得
        playerTransform = transform;

        // 追加: activeSkillsリスト内の各スキルを初期化
        if (BattleManager.instance != null)
        {
            foreach (ActiveSkillScript skill in activeSkills)
            {
                skill.Initialize(BattleManager.instance);
            }
        }
        else
        {
            Debug.LogError("PlayerSkillManager: BattleManager.instance が見つかりません。スキルの初期化に失敗しました。");
        }
    }

    void Update()
    {
        // ★★★ クールダウンを更新する ★★★
        foreach (ActiveSkillScript skill in activeSkills)
        {
            // Time.deltaTimeを使用して、フレームごとにクールダウンを減らす
            skill.UpdateCooldown(Time.deltaTime);
        }

        // ★★★ スキルの発動処理 ★★★
        // プレイヤーが持つ全てのスキルをループしてチェック
        foreach (ActiveSkillScript skill in activeSkills)
        {
            // スキルごとの発動条件をチェック
            // CheckConditionはクールダウンも内部でチェックするため、CanUse()は不要
            if (skill.CheckCondition(playerTransform))
            {
                // 条件を満たしていればスキルを実行
                skill.Execute(playerTransform);

                // クールダウンを開始
                skill.StartCooldown();
            }
        }
    }

    // 以前のFixedUpdate()メソッドは削除します。
    // クールダウンの更新はすべてUpdate()で行います。
}
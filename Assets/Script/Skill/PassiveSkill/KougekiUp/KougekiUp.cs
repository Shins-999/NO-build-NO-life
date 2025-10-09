using UnityEngine;

[CreateAssetMenu(fileName = "PassiveSkill_KougekiUp", menuName = "Passive Skill/Kougeki Up")]
public class KougekiUp : PassiveSkillScript
{
    [Header("パッシブスキル設定")]
    public string passiveName = "攻撃力アップ";
    public Sprite icon;
    [TextArea(3, 5)]
    public string description = "プレイヤーのダメージを〇〇倍にする。";

    [Tooltip("このスキルが与えるダメージ倍率 (例: 1.1で10%アップ)")]
    public float damageMultiplierBonus = 1.1f;

    public void ApplyPassiveEffect()
    {
        if (PlayerStatsManager.instance != null)
        {
            // this を uniqueSource として渡すことで、このScriptableObjectのインスタンスが識別子となる
            PlayerStatsManager.instance.AddAcquiredSkillDamageMultiplier(this, damageMultiplierBonus);
            Debug.Log($"パッシブスキル '{passiveName}' が適用されました。ダメージ {damageMultiplierBonus}倍ボーナス！");
        }
    }
    public void RemovePassiveEffect()
    {
        if (PlayerStatsManager.instance != null)
        {
            // this を uniqueSource として渡すことで、このScriptableObjectのインスタンスを削除
            PlayerStatsManager.instance.RemoveAcquiredSkillDamageMultiplier(this);
            Debug.Log($"パッシブスキル '{passiveName}' が解除されました。ダメージ {damageMultiplierBonus}倍ボーナスを削除。");
        }
    }
}
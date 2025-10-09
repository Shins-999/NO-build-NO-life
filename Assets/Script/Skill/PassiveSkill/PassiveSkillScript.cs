using UnityEngine;

// UnityエディタのCreateメニューからこのタイプのパッシブスキルアセットを作成できるようにする
[CreateAssetMenu(fileName = "PassiveSkill_New", menuName = "Passive Skill/New Passive Skill")]
public abstract class PassiveSkillScript : ScriptableObject
{
    [Header("Passive Skill Basic Info")]
    public string passiveSkillName = "New Passive Skill"; // パッシブスキルの名前
    public Sprite passiveSkillIcon; // パッシブスキルのアイコン
    [TextArea] public string passiveSkillDescription; // パッシブスキルの説明

    // このメソッドは、パッシブスキルを習得した際に呼び出され、効果を適用します。
    // 引数には、効果を適用する対象（例: プレイヤーのGameObjectやPlayerStatusManagerなど）を渡します。
    public virtual void ApplyEffect(GameObject target)
    {
        // ここにパッシブスキルの共通の適用ロジックを記述します。
        // 例えば、特定のステータスを更新するマネージャーの参照を取得するなど。
        Debug.Log($"パッシブスキル: '{passiveSkillName}' 取得");
    }

    // 必要であれば、効果を解除するメソッドなども追加できます
    // public virtual void RemoveEffect(GameObject target) { /* ... */ }
}
using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PlayerStatsManager : MonoBehaviour
{
    public static PlayerStatsManager instance { get; private set; }

    [Header("基本ステータス")]
    public float baseMoveSpeed = 5f;
    public float baseAttackPower = 10f;
    public float baseMagicPower = 10f;
    public float baseDefense = 0f;
    public float baseMaxHealth = 20f;
    public float baseCriticalRate = 0.05f; // 5%
    public float baseCriticalDamageBonus = 0.5f; // +50%

    [Header("個別倍率とカット率")]
    public float moveSpeedMultiplier = 1.0f;
    public float attackPowerMultiplier = 1.0f;
    public float magicPowerMultiplier = 1.0f;
    public float damageCutRate = 0.0f; // 全体ダメージカット率
    public float magicDamageCutRate = 0.0f; // 魔法ダメージカット率

    [Header("取得済みスキルによるダメージ倍率 (X, Y, Z...)")]
    private Dictionary<ScriptableObject, float> acquiredSkillDamageMultipliers = new Dictionary<ScriptableObject, float>();

    // 動的なダメージ倍率を追加するメソッド
    // uniqueSource: この倍率を提供するスキルScriptableObjectのインスタンス (AttackUpPassiveSkillなど)
    // multiplier: そのスキルが与える倍率 (例: 1.1f)
    public void AddAcquiredSkillDamageMultiplier(ScriptableObject uniqueSource, float multiplier)
    {
        if (uniqueSource == null)
        {
            Debug.LogError("AddAcquiredSkillDamageMultiplier: uniqueSource is null.");
            return;
        }
        if (multiplier <= 0)
        {
            Debug.LogWarning($"AddAcquiredSkillDamageMultiplier: Multiplier for '{uniqueSource.name}' is invalid ({multiplier}). Must be positive.");
            return;
        }

        if (acquiredSkillDamageMultipliers.ContainsKey(uniqueSource))
        {
            // 同じスキルが既に登録されている場合は、新しい値を上書き（または何もしない、ゲームデザインによる）
            // 今回は「同じ名義なら上書き」という意図を汲んで、既存の値を更新します。
            acquiredSkillDamageMultipliers[uniqueSource] = multiplier;
            Debug.Log($"Acquired Skill '{uniqueSource.name}' multiplier updated to: {multiplier}. Total: {GetTotalAcquiredSkillMultiplier()}");
        }
        else
        {
            acquiredSkillDamageMultipliers.Add(uniqueSource, multiplier);
            Debug.Log($"Acquired Skill '{uniqueSource.name}' added. Multiplier: {multiplier}. Total: {GetTotalAcquiredSkillMultiplier()}");
        }
    }

    // 動的なダメージ倍率を削除するメソッド
    public void RemoveAcquiredSkillDamageMultiplier(ScriptableObject uniqueSource)
    {
        if (uniqueSource == null)
        {
            Debug.LogError("RemoveAcquiredSkillDamageMultiplier: uniqueSource is null.");
            return;
        }

        if (acquiredSkillDamageMultipliers.Remove(uniqueSource))
        {
            Debug.Log($"Acquired Skill '{uniqueSource.name}' removed. Total: {GetTotalAcquiredSkillMultiplier()}");
        }
        else
        {
            Debug.LogWarning($"RemoveAcquiredSkillDamageMultiplier: Skill '{uniqueSource.name}' not found in list.");
        }
    }

    private float GetTotalAcquiredSkillMultiplier()
    {
        float total = 1.0f;
        foreach (var pair in acquiredSkillDamageMultipliers)
        {
            total *= pair.Value;
        }
        return total;
    }
    public IReadOnlyDictionary<ScriptableObject, float> AcquiredSkillDamageMultipliersReadonly => acquiredSkillDamageMultipliers;

    // 特定のスキルが現在取得済みかをチェック
    public bool IsSkillAcquired(ScriptableObject skill)
    {
        return acquiredSkillDamageMultipliers.ContainsKey(skill);
    }

    [SerializeField] private int maxHp = 20; // 最大HP
    private int _initialMaxHp;
    public int MaxHp => maxHp;
    public float MoveSpeedMultiplier // PlayerMovement.cs の MoveSpeed に対応
    {
        get { return moveSpeedMultiplier; }
        set { moveSpeedMultiplier = value; }
    }

    public float MoveSpeed
    {
        get { return baseMoveSpeed * moveSpeedMultiplier; }
    }

    public float AttackPower // Zangeki.cs などに対応
    {
        get { return baseAttackPower; }
    }

    public float MagicPower // Honoo.cs などに対応
    {
        get { return baseMagicPower; }
    }

    public float Defense // PlayerHealth.cs などに対応
    {
        get { return baseDefense; }
    }

    public float DamageCutRate // PlayerHealth.cs などに対応
    {
        get { return damageCutRate; }
    }

    public float MagicDamageCutRate // PlayerHealth.cs などに対応
    {
        get { return magicDamageCutRate; }
    }

    public float CriticalRate // EnemyHealth.cs などに対応
    {
        get { return baseCriticalRate; }
    }

    public float CriticalDamageBonus // EnemyHealth.cs などに対応
    {
        get { return baseCriticalDamageBonus; }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // シーンをまたいで保持する場合
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "HomeScene")
        {
            Destroy(gameObject);
            instance = null;
        }
    }

    // --- 各ステータスを変更するためのメソッド ---
    // ... (他の Set/Add/Multiply メソッドは省略) ...

    // 最大HP
    public void SetMaxHp(int value)
    {
        int oldMaxHp = maxHp;
        maxHp = value;
        // 増加した量だけ現在HPを増やす
        int hpIncreaseAmount = maxHp - oldMaxHp;
        NotifyPlayerHealthHpChange(hpIncreaseAmount);
    }
    public void AddMaxHp(int amount)
    {
        maxHp += amount;
        NotifyPlayerHealthHpChange(amount); // amount だけ現在HPを増やす
    }
    public void MultiplyMaxHp(float multiplier)
    {
        int oldMaxHp = maxHp;
        maxHp = Mathf.RoundToInt(maxHp * multiplier);
        // 増加した量だけ現在HPを増やす
        int hpIncreaseAmount = maxHp - oldMaxHp;
        NotifyPlayerHealthHpChange(hpIncreaseAmount);
    }

    // PlayerHealth に変更を通知し、現在のHPを更新させるプライベートメソッド
    private void NotifyPlayerHealthHpChange(int hpChangeAmount)
    {
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.currentHp += hpChangeAmount; // 現在HPを増やす
            playerHealth.OnMaxHpChanged(); // 最大HPの変更を通知し、UI更新や現在HPの調整を行わせる
        }
    }

    public void MultiplyPhysicalDamageMultiplier(float multiplier)
    {
        attackPowerMultiplier *= multiplier;
    }

    public float GetPlayerOverallDamageBase(DamageType damageType)
    {
        float calculatedBase = 1.0f;

        if (damageType == DamageType.Physical)
        {
            calculatedBase *= AttackPower; // baseAttackPower が返される
        }
        else if (damageType == DamageType.Magical)
        {
            calculatedBase *= MagicPower; // baseMagicPower が返される
        }

        // 2. 攻撃力倍率 または 魔力倍率を乗算
        if (damageType == DamageType.Physical)
        {
            calculatedBase *= attackPowerMultiplier;
        }
        else if (damageType == DamageType.Magical)
        {
            calculatedBase *= magicPowerMultiplier;
        }

        // 3. スキル倍率 (X * Y * ...) を乗算
        calculatedBase *= GetTotalAcquiredSkillMultiplier();

        return calculatedBase;
    }

    // ... (ResetAllStatsToInitial および SaveInitialStats は省略) ...
}
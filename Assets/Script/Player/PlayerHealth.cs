using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayerHealth : MonoBehaviour
{
    public float currentHp;
    // maxHp フィールドはもう PlayerStatsManager から直接参照するので不要
    // public float maxHp; 

    public bool isInvincible = false;
    public float invincibleDuration = 1f;
    private float invincibleTimer = 0f;

    public GameObject fullHeartPrefab;
    public GameObject halfHeartPrefab;
    public GameObject emptyHeartPrefab;
    public Transform heartsParent;
    private List<Image> heartsList = new List<Image>();

    private GameObject playerObject;

    void Start()
    {
        Time.timeScale = 1f;

        if (PlayerStatsManager.instance == null)
        {
            Debug.LogError("PlayerHealth.Start: PlayerStatsManager.instance が見つかりません。PlayerHealth は正しく動作しません。");
            enabled = false;
        }
        else
        {
            // PlayerStatsManager から現在の最大HPを取得して currentHp を初期化
            currentHp = PlayerStatsManager.instance.MaxHp;
            UpdateHpUI();
        }

        playerObject = gameObject;
    }

    void Update()
    {
        if (isInvincible)
        {
            invincibleTimer += Time.deltaTime;
            if (invincibleTimer >= invincibleDuration)
            {
                isInvincible = false;
                invincibleTimer = 0f;
            }
        }
    }

    public void TakeDamage(float damage, DamageType damageType)
    {
        if (!isInvincible)
        {
            float finalDamage = damage;
            if (PlayerStatsManager.instance != null)
            {
                finalDamage -= PlayerStatsManager.instance.Defense;
                finalDamage *= PlayerStatsManager.instance.DamageCutRate;

                if (damageType == DamageType.Magical)
                {
                    finalDamage *= PlayerStatsManager.instance.MagicDamageCutRate;
                }
            }

            if (finalDamage <= 0)
            {
                finalDamage = 1;
            }

            currentHp -= (int)finalDamage;
            currentHp = Mathf.Max(0, currentHp);
            UpdateHpUI();

            if (currentHp <= 0)
            {
                Die();
            }
            else
            {
                isInvincible = true;
                invincibleTimer = 0f;
            }
        }
    }

    public void Heal(float amount)
    {
        if (PlayerStatsManager.instance != null)
        {
            // PlayerStatsManager の MaxHp を使って回復量を制限
            currentHp = Mathf.Min(PlayerStatsManager.instance.MaxHp, currentHp + amount);
        }
        // else の場合、このメソッドは Manager なしでは正常に動作しない可能性が高いので、特に処理しない
        UpdateHpUI();
    }

    // PlayerStatsManager から最大HPが更新されたときに呼び出す新しいメソッド
    public void OnMaxHpChanged()
    {
        if (PlayerStatsManager.instance != null)
        {
            // 現在のHPが新しい最大HPを超えないように調整
            currentHp = Mathf.Min(currentHp, PlayerStatsManager.instance.MaxHp);
            UpdateHpUI();
        }
    }

    void Die()
    {
        Debug.Log("PlayerHealth.cs Die関数発動");
        // プレイヤーオブジェクトを非アクティブにする
        gameObject.SetActive(false);

        // BattleManagerのゲームオーバー処理を呼び出す
        BattleManager battleManager = FindObjectOfType<BattleManager>();
        if (battleManager != null)
        {
            battleManager.HandleGameOver();
        }
    }

    void UpdateHpUI()
    {
        foreach (Image heart in heartsList)
        {
            if (heart != null && heart.gameObject != null)
            {
                Destroy(heart.gameObject);
            }
        }
        heartsList.Clear();

        // ここも PlayerStatsManager から MaxHp を直接参照
        float displayMaxHp = PlayerStatsManager.instance != null ? PlayerStatsManager.instance.MaxHp : 0; // nullチェック

        int numFullHearts = Mathf.FloorToInt(currentHp / 2f);
        int remainingHp = Mathf.FloorToInt(currentHp % 2);
        int maxHearts = Mathf.CeilToInt(displayMaxHp / 2f);

        for (int i = 0; i < numFullHearts; i++)
        {
            GameObject heartObject = Instantiate(fullHeartPrefab, heartsParent);
            if (heartObject != null)
            {
                heartsList.Add(heartObject.GetComponent<Image>());
            }
        }

        if (remainingHp == 1)
        {
            GameObject heartObject = Instantiate(halfHeartPrefab, heartsParent);
            if (heartObject != null)
            {
                heartsList.Add(heartObject.GetComponent<Image>());
            }
        }

        int numEmptyHearts = maxHearts - heartsList.Count;
        for (int i = 0; i < numEmptyHearts; i++)
        {
            GameObject heartObject = Instantiate(emptyHeartPrefab, heartsParent);
            if (heartObject != null)
            {
                heartsList.Add(heartObject.GetComponent<Image>());
            }
        }
    }
}
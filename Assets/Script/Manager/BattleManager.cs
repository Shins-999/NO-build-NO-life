using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // TextMeshProを使用する場合
using UnityEngine.Events; // イベントを使用する場合
using UnityEngine.UI; // Legacy Textを使用する場合

public class BattleManager : MonoBehaviour
{
    public Transform playerTransform;

    public float baseWaveDuration = 30f; // ウェーブの制限時間（秒）
    public float waveDurationIncrease = 20f; //ウェーブごとの制限時間増加量（秒）
    public float maxWaveDuration = 300f; // 最大ウェーブ制限時間（秒）
    private float currentWaveDuration; // 現在のウェーブの制限時間
    public float CurrentWaveDuration
    {
        get { return currentWaveDuration; }
        // 必要に応じて set アクセサーを追加することもできます
    }
    private float currentTime; // 現在の経過時間
    private int currentWave = 0; // 現在のウェーブ数
    private bool isTimerRunning = true;
    private float timer = 0f;
    private bool waveStart = false;
    public GameObject gameOverScreen;
    public TextMeshProUGUI timerText_TMP; // TextMeshProを使用する場合
    public TextMeshProUGUI waveText_TMP; // ウェーブ数表示用 (TextMeshPro)
    public Text waveText_Legacy; // ウェーブ数表示用 (Legacy Text)
    public UnityEngine.UI.Text timerText_Legacy;
    public WaveTimer waveTimer; // WaveTimerコンポーネントへの参照
    public EnemySpawner enemySpawner; // EnemySpawnerコンポーネントへの参照
    public static BattleManager instance;
    private bool isFirstBattleSceneLoad = true;
    public int CurrentWave // プロパティ
    {
        get { return currentWave; }
        set
        {
            if (value > 0 && value <= enemySpawner.waves.Count) // waves は EnemySpawner クラスのリストだと仮定
            {
                currentWave = value - 1; // 内部のインデックスは 0 始まりなので -1
            }
            else
            {
                Debug.LogWarning("指定されたウェーブ番号は無効です。");
            }
        }
    }
    void Start()
    {
        waveTimer = GetComponent<WaveTimer>();
        Debug.Log("ゲーム開始");
        if (waveTimer == null)
        {
            Debug.LogError("WaveTimer script not found on this GameObject!");
        }
        else
        {
            waveTimer.onTimerEnd.AddListener(EndWave);
        }
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogError("BattleManager: Playerオブジェクトが見つかりません。");
        }
    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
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

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "BattleScene")
        {
            // BattleScene 内の Timer Text オブジェクトを探してアサイン
            GameObject timerTextObject = GameObject.Find("Timer Text"); // Timer Text オブジェクトの名前を指定
            if (timerTextObject != null)
            {
                timerText_TMP = timerTextObject.GetComponent<TextMeshProUGUI>(); // TextMeshPro を使用する場合
                // timerText_TMP = timerTextObject.GetComponent<Text>(); // Legacy Text を使用する場合
            }
            else
            {
                Debug.LogError("BattleScene に TimerText オブジェクトが見つかりません！");
            }
            // BattleScene 内の Wave Text オブジェクトを探してアサイン
            GameObject waveTextObject = GameObject.Find("Wave Text"); // Wave Text オブジェクトの名前を指定
            if (waveTextObject != null)
            {
                waveText_TMP = waveTextObject.GetComponent<TextMeshProUGUI>(); // TextMeshPro を使用する場合
                // waveText_TMP = waveTextObject.GetComponent<Text>(); // Legacy Text を使用する場合
            }
            else
            {
                Debug.LogError("BattleScene に WaveText オブジェクトが見つかりません！");
            }
            if (isFirstBattleSceneLoad)
            {
                StartNextWave();
                isFirstBattleSceneLoad = false;
            }
            isTimerRunning = true;
        }
    }
    void StartNextWave()
    {
        isTimerRunning = true;
        currentWave++;
        Debug.Log("ウェーブ" + currentWave + "開始");
        // 現在の制限時間を計算
        currentWaveDuration = Mathf.Min(baseWaveDuration + (currentWave - 1) * waveDurationIncrease, maxWaveDuration);

        if (waveTimer != null)
        {
            waveTimer.waveDuration = baseWaveDuration;
            waveTimer.ResetTimer();
        }
        if (enemySpawner != null)
        {
            enemySpawner.CurrentWave = currentWave;
            enemySpawner.SpawnEnemiesInWave();
        }
        UpdateWaveUI();
    }

    public void EndWave()
    {
        Debug.Log("ウェーブ" + currentWave + "終了");
        currentTime = 0;
        LoadSkillSelectScreen();
    }
    void LoadSkillSelectScreen()
    {
        SceneManager.LoadScene("SkillSelectScreen");
    }
    public void NextWave() // スキル選択画面のボタンから呼ばれる
    {
        StartNextWave();
    }

    public void HandleGameOver()
    {

        // ゲームオーバー画面を表示
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }

        // ゲームを一時停止
        Time.timeScale = 0f;
    }
    void Update()
    {
        if (isTimerRunning)
        {
            UpdateWaveUI();
            UpdateTimerUI();
            currentTime += Time.deltaTime; // 毎フレーム時間を増やす
            if (currentTime >= currentWaveDuration) // 今の経過時間が制限時間を超えていれば
            {
                currentTime = currentWaveDuration;
                isTimerRunning = false;
                waveTimer.onTimerEnd.Invoke(); // タイマー終了イベントを発火
            }
        }
    }

    void UpdateWaveUI()
    {
        if (waveText_TMP != null)
        {
            waveText_TMP.text = "wave: " + currentWave;
        }
        else if (waveText_Legacy != null)
        {
            waveText_Legacy.text = "wave: " + currentWave;
        }
        else
        {
            Debug.LogWarning("Wave Text UI element not assigned!");
        }
    }
    void UpdateTimerUI()
    {
        int remainingTime = Mathf.CeilToInt(currentWaveDuration - currentTime); // 残り時間を整数で表示（切り上げ）

        if (timerText_TMP != null)
        {
            timerText_TMP.text = remainingTime.ToString();
        }
        else if (timerText_Legacy != null)
        {
            timerText_Legacy.text = remainingTime.ToString();
        }
        else
        {
            Debug.LogWarning("Timer Text UI element not assigned!");
        }
    }
    public void ResetBattleState()
    {
        currentWave = 0;
        timer = 0f;
        waveStart = false;
        // 必要に応じて、敵の残数やスポナーの状態などもリセットする
        if (enemySpawner != null)
        {
            enemySpawner.ResetSpawner(); // EnemySpawner にリセット関数を作成する必要があるかもしれません
        }
        Debug.Log("バトル状態をリセットしました");
    }
}
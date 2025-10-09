using UnityEngine;
using UnityEngine.Events;

public class WaveTimer : MonoBehaviour
{
    public float waveDuration = 100f; // ウェーブの制限時間（秒）
    private float currentTime = 0f; // 現在の経過時間
    private bool isTimerRunning = false;

    public UnityEvent onTimerEnd; // タイマー終了時に発行するイベント
    public BattleManager battleManager;

    private static int updateCounter = 0;

    void Start()
    {
        battleManager = GetComponent<BattleManager>();
        ResetTimer(); // 初期化時にタイマーをリセットして開始
        if (onTimerEnd == null)
        {
            onTimerEnd = new UnityEvent(); // イベントの初期化
        }
    }

    void Update()
    {
        updateCounter++;
        if (isTimerRunning)
        {
            currentTime += Time.deltaTime;
            if (currentTime >= waveDuration)
            {
                currentTime = battleManager.CurrentWaveDuration;
                isTimerRunning = false;
                Debug.Log("Update() called this many times before Invoke: " + updateCounter);
                updateCounter = 0; // カウンターをリセット
                onTimerEnd.Invoke(); // タイマー終了イベントを発行
            }
        }
    }

    public void PauseTimer()
    {
        isTimerRunning = false;
    }

    public void ResumeTimer()
    {
        isTimerRunning = true;
    }

    public void ResetTimer()
    {
        currentTime = 0f;
        isTimerRunning = true;
    }

    // BattleManagerから制限時間を設定できるようにする
    public void SetDuration(float duration)
    {
        waveDuration = duration;
    }

    // 現在の残り時間を取得 (BattleManagerのUI更新などで使用)
    public float GetRemainingTime()
    {
        return Mathf.Max(0, waveDuration - currentTime);
    }
}
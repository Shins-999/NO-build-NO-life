using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneButton : MonoBehaviour
{
    public string sceneToLoad;

    // LoadSceneButton.LoadScene: シーンロード
    public void LoadScene()
    {
        if (string.IsNullOrEmpty(sceneToLoad)) // NULLまたは空文字列チェック
        {
            Debug.LogWarning("LoadSceneButton.LoadScene: ロードするシーン名が設定されていません"); // デバッグ用ログ
            return;
        }
        SceneManager.LoadScene(sceneToLoad);
        Debug.Log($"LoadSceneButton.LoadScene: シーン {sceneToLoad} をロード"); // デバッグ用ログ
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

// 게임을 끈다. 웹 빌드는 스스로 끌 수 없어 타이틀로 돌아간다
public static class GameQuitter
{
    private const string TitleSceneName = "TitleScene";

    public static void Quit()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            // 다른 빌드는 꺼질 때 PlayerDataManager가 저장하지만, 웹은 꺼지지 않으므로 직접 저장한다
            if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.Save();
            SceneManager.LoadScene(TitleSceneName);
            return;
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

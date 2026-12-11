using UnityEngine;
using UnityEngine.SceneManagement;

namespace RelayYard
{
    // Midterm-style scene switching: UI calls LoadScene(string); goal uses
    // an optional trigger, with a gate guard to prevent premature victory.
    [DisallowMultipleComponent]
    public sealed class SceneLoader : MonoBehaviour
    {
        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName) ||
                !Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError("[SceneLoader] Scene is missing from the active Build Profiles scene list: " + sceneName);
                return;
            }
            Time.timeScale = 1f; // Never carry a paused state into another scene.
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }

        public void LoadGame() => LoadScene("Game");
        public void LoadMenu() => LoadScene("MainMenu");
        public void RestartGame() => LoadScene("Game");

        public void QuitGame()
        {
            Time.timeScale = 1f;
            PlayerPrefs.Save();
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        public static void LoadResult()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Win", LoadSceneMode.Single);
        }
    }
}

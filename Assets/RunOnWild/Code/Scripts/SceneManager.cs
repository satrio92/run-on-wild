// ============================================================
// FILE: SceneManager.cs
// ATTACH TO: empty GameObject "SceneManager" - taruh SATU di scene MainMenu,
// dan SATU LAGI (object terpisah) di scene Gameplay
// ============================================================

using UnityEngine;

public class SceneManager : MonoBehaviour
{
    [Header("Scene Names")]
    [Tooltip("Harus persis sama kayak nama file scene & terdaftar di Build Settings.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string gameplaySceneName = "Gameplay";

    [Header("Pause Menu (isi ini KALAU script ditaruh di scene Gameplay - kosongin di MainMenu)")]
    [SerializeField] private GameObject pauseMenuUI;

    private bool isPaused = false;

    private void Update()
    {
        // Toggle pause pake tombol ESC - cuma aktif kalau pauseMenuUI di-assign (berarti di Gameplay)
        if (pauseMenuUI != null && Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    // ===================== MAIN MENU =====================

    public void PlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(gameplaySceneName);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ===================== GAMEPLAY / PAUSE =====================

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; // reset dulu, biar scene baru gak ikutan freeze
        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // reset sebelum pindah scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
    }
}
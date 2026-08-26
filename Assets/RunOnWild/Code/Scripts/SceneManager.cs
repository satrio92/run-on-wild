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
    [SerializeField] private string creditsSceneName = "CreditsScene";

    [Header("Pause Menu (isi ini KALAU script ditaruh di scene Gameplay - kosongin di MainMenu)")]
    [SerializeField] private GameObject pauseMenuUI;

    private bool isPaused = false;

    private void Start()
    {
        // Kalau script ini di scene Gameplay (pauseMenuUI ke-assign), pastiin menu
        // disable dari awal apapun kondisi aktif/nonaktifnya di Hierarchy, dan
        // reset state (timescale, isPaused) - ini juga otomatis kejalanin ulang
        // tiap kali RestartLevel() reload scene ini.
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
            isPaused = false;
            Time.timeScale = 1f;
            LockCursor();
        }
    }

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

    public void GoToCredits()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(creditsSceneName);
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
        UnlockCursor();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        LockCursor();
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

    // ===================== CURSOR HELPERS =====================

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
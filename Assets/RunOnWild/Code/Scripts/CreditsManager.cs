// ============================================================
// FILE: CreditsUI.cs
// ATTACH TO: empty GameObject "CreditsUI" di scene CreditsScene
// ============================================================

using UnityEngine;

public class CreditsManager : MonoBehaviour
{
    [Header("Scene Target")]
    [Tooltip("Harus persis sama kayak nama file scene & terdaftar di Build Settings.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GoToMainMenu();
        }
    }

    /// <summary>
    /// Panggil ini dari OnClick tombol X di layar.
    /// </summary>
    public void GoToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
    }
}
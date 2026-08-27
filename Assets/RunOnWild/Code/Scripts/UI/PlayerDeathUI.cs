// ============================================================
// FILE: PlayerDeathUI.cs
// ATTACH TO: object kosong "PlayerDeathUI" di scene Gameplay
// ============================================================
//
// Subscribe ke PlayerStats.OnPlayerDeath - begitu player mati, munculin
// overlay darah full-screen, teks "Player Meninggal", countdown mundur
// (real-time, gak kepengaruh Time.timeScale), lalu auto-restart lewat
// SceneManager begitu countdown habis.

using System.Collections;
using UnityEngine;
using TMPro;
using Game.Stats;

public class PlayerDeathUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag object SceneManager yang ada di scene Gameplay ini.")]
    [SerializeField] private SceneManager sceneManager;

    [Header("UI Elements")]
    [Tooltip("Parent panel berisi blood image + text - default HARUS nonaktif di Hierarchy.")]
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private TMP_Text deathText;
    [SerializeField] private TMP_Text countdownText;

    [Header("Audio (opsional - kosongin kalau belum ada clip)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deathClip;

    [Header("Countdown Settings")]
    [SerializeField] private int countdownStart = 10;

    private void OnEnable()
    {
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.OnPlayerDeath += HandlePlayerDeath;
        }
    }

    private void OnDisable()
    {
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.OnPlayerDeath -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        if (deathPanel != null) deathPanel.SetActive(true);
        if (deathText != null) deathText.text = "Player Meninggal";

        // Cursor perlu dimunculin lagi meskipun ini bukan pause menu biasa,
        // biar kalau nanti ada tombol di death screen tetep bisa diklik.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (audioSource != null && deathClip != null)
        {
            audioSource.PlayOneShot(deathClip);
        }

        StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        int remaining = countdownStart;
        if (countdownText != null) countdownText.text = remaining.ToString();

        while (remaining > 0)
        {
            yield return new WaitForSecondsRealtime(1f); // real-time, tetap jalan walau Time.timeScale = 0
            remaining--;
            if (countdownText != null) countdownText.text = remaining.ToString();
        }

        if (sceneManager != null)
        {
            sceneManager.RestartLevel();
        }
    }
}
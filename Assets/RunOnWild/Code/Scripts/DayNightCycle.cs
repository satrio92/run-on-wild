// ============================================================
// FILE: DayNightCycle.cs
// ATTACH TO: Empty GameObject baru (misal "DayNightManager")
// ============================================================
//
// Mengatur siklus waktu in-game, rotasi + warna Directional Light,
// dan event day/night buat sistem lain (TemperatureSystem nanti) subscribe.

using System;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag Directional Light yang sudah ada di scene ke sini.")]
    [SerializeField] private Light sunLight;

    [Header("Time Settings")]
    [Tooltip("Berapa menit (real-time) untuk 1 siklus 24 jam penuh.")]
    [SerializeField] private float dayLengthInMinutes = 18f;
    [Tooltip("Waktu mulai saat Play (0-24, misal 8 = jam 8 pagi).")]
    [SerializeField] private float startTime = 8f;

    [Header("Day/Night Threshold")]
    [SerializeField] private float nightStartHour = 20f;
    [SerializeField] private float dayStartHour = 6f;

    [Header("Lighting Appearance")]
    [Tooltip("Warna cahaya matahari sepanjang waktu (kiri=jam 0, kanan=jam 24).")]
    [SerializeField] private Gradient lightColor;
    [Tooltip("Intensitas cahaya sepanjang waktu (0 = gelap total, 1 = terang penuh).")]
    [SerializeField] private AnimationCurve lightIntensity = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private float currentTime; // 0-24
    private bool isNight;

    public float CurrentTime => currentTime;
    public bool IsNight => isNight;

    // Event buat sistem lain (TemperatureSystem, dll) subscribe tanpa perlu polling sendiri.
    public event Action<float> OnHourChanged; // parameter: currentTime (0-24)
    public event Action OnNightStart;
    public event Action OnDayStart;

    private void Start()
    {
        currentTime = startTime;
        isNight = currentTime >= nightStartHour || currentTime < dayStartHour;
        UpdateLighting();
    }

    private void Update()
    {
        float hoursPerSecond = 24f / (dayLengthInMinutes * 60f);
        currentTime += hoursPerSecond * Time.deltaTime;

        if (currentTime >= 24f)
        {
            currentTime -= 24f;
        }

        UpdateLighting();
        CheckDayNightTransition();
        OnHourChanged?.Invoke(currentTime);
    }

    private void UpdateLighting()
    {
        if (sunLight == null) return;

        float t = currentTime / 24f;

        // Rotasi matahari: jam 6 = terbit (horizon), jam 12 = di atas, jam 18 = terbenam,
        // jam 0/24 = di bawah horizon (tengah malam).
        float sunAngle = (t * 360f) - 90f;
        sunLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);

        sunLight.color = lightColor.Evaluate(t);
        sunLight.intensity = lightIntensity.Evaluate(t);

        // Ambient/Environment lighting (cahaya "bias" yang nyinari semua object)
        // TIDAK otomatis ikut redup kalau Auto Generate lighting dimatikan (yang kita
        // matikan demi performa). RenderSettings.ambientIntensity ini murah secara
        // performa (cuma angka pengali, bukan proses baking ulang), jadi aman diubah
        // tiap frame supaya objek di scene (terrain, pohon, dll) ikut gelap saat malam,
        // bukan cuma langitnya doang.
        RenderSettings.ambientIntensity = lightIntensity.Evaluate(t);
    }

    private void CheckDayNightTransition()
    {
        bool nowIsNight = currentTime >= nightStartHour || currentTime < dayStartHour;

        if (nowIsNight && !isNight)
        {
            isNight = true;
            OnNightStart?.Invoke();
            Debug.Log("[DayNightCycle] Malam tiba.");
        }
        else if (!nowIsNight && isNight)
        {
            isNight = false;
            OnDayStart?.Invoke();
            Debug.Log("[DayNightCycle] Pagi tiba.");
        }
    }

    /// <summary>
    /// Dipakai nanti fitur Sleep - langsung skip waktu ke jam tertentu.
    /// </summary>
    public void SkipToTime(float targetHour)
    {
        currentTime = Mathf.Clamp(targetHour, 0f, 24f);
        UpdateLighting();
        CheckDayNightTransition();
    }
}
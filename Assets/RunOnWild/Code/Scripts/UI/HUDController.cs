using UnityEngine;
using UnityEngine.UI;
using Game.Stats;

namespace Game.UI
{
    /// <summary>
    /// Menampilkan status Hunger, Thirst, Stamina, Health di HUD.
    /// Subscribe ke event dari PlayerStats, jadi UI hanya update saat
    /// value berubah (bukan polling tiap frame di Update()).
    ///
    /// Setup di Inspector:
    /// - Bikin Canvas > 4 buah UI Slider (Hunger, Thirst, Stamina, Health)
    /// - Slider caranya: klik kanan di Canvas > UI > Slider, hapus Handle
    ///   kalau nggak perlu drag, set Interactable = false (ini display only)
    /// - Drag masing-masing Slider ke field di bawah lewat Inspector
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Stat Sliders")]
        [SerializeField] private Slider hungerSlider;
        [SerializeField] private Slider thirstSlider;
        [SerializeField] private Slider staminaSlider;
        [SerializeField] private Slider healthSlider;

        [Header("Optional: Text Label (kosongkan kalau nggak dipakai)")]
        [SerializeField] private Text hungerText;
        [SerializeField] private Text thirstText;
        [SerializeField] private Text staminaText;
        [SerializeField] private Text healthText;

        [Header("Optional: Low Stat Warning")]
        [SerializeField] private GameObject lowStatWarningUI; // misal teks "Kondisi Kritis!"
        [SerializeField] private float lowStatThreshold = 20f;

        private void OnEnable()
        {
            // Subscribe ke semua event PlayerStats.
            // Dipasang di OnEnable/OnDisable biar aman kalau HUD di-disable/enable ulang.
            // CATATAN: jangan baca nilai current stat di sini (misal buat inisialisasi
            // tampilan awal) - urutan Awake() antar GameObject di Unity tidak terjamin,
            // jadi PlayerStats.Awake() bisa saja belum sempat jalan saat OnEnable() ini
            // dipanggil, sehingga stats.Health/Stamina masih bernilai default 0.
            // Pembacaan nilai awal yang aman dilakukan di Start() - lihat di bawah.
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.OnHungerChanged += UpdateHunger;
                PlayerStats.Instance.OnThirstChanged += UpdateThirst;
                PlayerStats.Instance.OnStaminaChanged += UpdateStamina;
                PlayerStats.Instance.OnHealthChanged += UpdateHealth;
                PlayerStats.Instance.OnPlayerDeath += HandlePlayerDeath;
            }
        }

        private void Start()
        {
            // Unity menjamin SEMUA Awake() dari SEMUA object di scene sudah selesai
            // dijalankan sebelum Start() manapun dipanggil. Jadi di titik ini,
            // PlayerStats.Awake() (dan ResetStats()-nya) sudah pasti selesai,
            // aman untuk baca nilai current stat yang sebenarnya.
            InitializeDisplay();
        }

        private void OnDisable()
        {
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.OnHungerChanged -= UpdateHunger;
                PlayerStats.Instance.OnThirstChanged -= UpdateThirst;
                PlayerStats.Instance.OnStaminaChanged -= UpdateStamina;
                PlayerStats.Instance.OnHealthChanged -= UpdateHealth;
                PlayerStats.Instance.OnPlayerDeath -= HandlePlayerDeath;
            }
        }

        private void InitializeDisplay()
        {
            var stats = PlayerStats.Instance;
            UpdateHunger(stats.Hunger, stats.MaxHunger);
            UpdateThirst(stats.Thirst, stats.MaxThirst);
            UpdateStamina(stats.Stamina, stats.MaxStamina);
            UpdateHealth(stats.Health, stats.MaxHealth);
        }

        private void UpdateHunger(float current, float max)
        {
            SetSlider(hungerSlider, current, max);
            SetText(hungerText, current);
            CheckLowStat(current, max);
        }

        private void UpdateThirst(float current, float max)
        {
            SetSlider(thirstSlider, current, max);
            SetText(thirstText, current);
            CheckLowStat(current, max);
        }

        private void UpdateStamina(float current, float max)
        {
            SetSlider(staminaSlider, current, max);
            SetText(staminaText, current);
        }

        private void UpdateHealth(float current, float max)
        {
            SetSlider(healthSlider, current, max);
            SetText(healthText, current);
        }

        private void SetSlider(Slider slider, float current, float max)
        {
            if (slider == null) return;
            slider.maxValue = max;
            slider.value = current;
        }

        private void SetText(Text label, float current)
        {
            if (label == null) return;
            label.text = Mathf.CeilToInt(current).ToString();
        }

        private void CheckLowStat(float current, float max)
        {
            if (lowStatWarningUI == null) return;

            bool isLow = current <= lowStatThreshold;
            lowStatWarningUI.SetActive(isLow);
        }

        private void HandlePlayerDeath()
        {
            Debug.Log("[HUDController] Menampilkan UI Game Over.");
            // TODO: aktifkan panel Game Over di sini, atau panggil GameManager.Instance.GameOver()
        }
    }
}
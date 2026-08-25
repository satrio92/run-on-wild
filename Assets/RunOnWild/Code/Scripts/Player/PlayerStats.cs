using System;
using UnityEngine;
using Game.Utility;

namespace Game.Stats
{
    /// <summary>
    /// Menyimpan dan mengatur semua status survival player:
    /// Hunger, Thirst, Stamina, Health.
    /// Semua stat berkurang seiring waktu (decay), dan saling mempengaruhi
    /// (misal Hunger/Thirst habis -> Health ikut turun).
    ///
    /// Script lain (ResourceNode, Campfire, dsb) tinggal panggil:
    /// PlayerStats.Instance.Eat(amount);
    /// PlayerStats.Instance.Drink(amount);
    /// </summary>
    public class PlayerStats : Singleton<PlayerStats>
    {
        [Header("Max Values")]
        [SerializeField] private float maxHunger = 100f;
        [SerializeField] private float maxThirst = 100f;
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float maxHealth = 100f;

        [Header("Decay Rate (per second)")]
        [SerializeField] private float hungerDecayRate = 0.5f;
        [SerializeField] private float thirstDecayRate = 0.8f;
        [SerializeField] private float staminaRegenRate = 5f;   // regen saat idle/tidak sprint
        [SerializeField] private float staminaDrainRate = 15f;  // drain saat sprint (dipanggil dari PlayerController)

        [Header("Critical Thresholds")]
        [SerializeField] private float criticalThreshold = 0f;   // hunger/thirst di titik ini mulai nge-drain health
        [SerializeField] private float healthDrainRate = 2f;     // seberapa cepat health turun saat hunger/thirst kritis

        [Header("Current Values (read-only saat runtime)")]
        [SerializeField] private float currentHunger;
        [SerializeField] private float currentThirst;
        [SerializeField] private float currentStamina;
        [SerializeField] private float currentHealth;

        // Public getter (dipakai HUDController buat update UI)
        public float Hunger => currentHunger;
        public float Thirst => currentThirst;
        public float Stamina => currentStamina;
        public float Health => currentHealth;

        public float MaxHunger => maxHunger;
        public float MaxThirst => maxThirst;
        public float MaxStamina => maxStamina;
        public float MaxHealth => maxHealth;

        public bool IsDead { get; private set; } = false;

        // Event untuk UI / sistem lain yang butuh tahu perubahan stat.
        // HUDController tinggal subscribe ke event ini biar nggak perlu Update() sendiri.
        public event Action<float, float> OnHungerChanged;   // current, max
        public event Action<float, float> OnThirstChanged;
        public event Action<float, float> OnStaminaChanged;
        public event Action<float, float> OnHealthChanged;
        public event Action OnPlayerDeath;

        protected override void Awake()
        {
            base.Awake();
            ResetStats();
        }

        private void Update()
        {
            if (IsDead) return;

            DecayStats(Time.deltaTime);
            RegenStamina(Time.deltaTime);
            HandleCriticalState(Time.deltaTime);
        }

        private void ResetStats()
        {
            currentHunger = maxHunger;
            currentThirst = maxThirst;
            currentStamina = maxStamina;
            currentHealth = maxHealth;
            IsDead = false;
        }

        private void DecayStats(float deltaTime)
        {
            SetHunger(currentHunger - hungerDecayRate * deltaTime);
            SetThirst(currentThirst - thirstDecayRate * deltaTime);
        }

        private void RegenStamina(float deltaTime)
        {
            // Regen otomatis kalau stamina belum penuh.
            // Kalau player sprint, PlayerController yang panggil DrainStamina() secara manual tiap frame.
            if (currentStamina < maxStamina)
            {
                SetStamina(currentStamina + staminaRegenRate * deltaTime);
            }
        }

        private void HandleCriticalState(float deltaTime)
        {
            bool isCritical = currentHunger <= criticalThreshold || currentThirst <= criticalThreshold;

            if (isCritical)
            {
                SetHealth(currentHealth - healthDrainRate * deltaTime);
            }
        }

        // ============ PUBLIC METHODS - dipanggil dari sistem lain ============

        /// <summary>Dipanggil ResourceNode/item makanan saat player makan.</summary>
        public void Eat(float amount)
        {
            SetHunger(currentHunger + amount);
        }

        /// <summary>Dipanggil ResourceNode/sumber air saat player minum.</summary>
        public void Drink(float amount)
        {
            SetThirst(currentThirst + amount);
        }

        /// <summary>Dipanggil PlayerController tiap frame saat sprint.</summary>
        public void DrainStamina(float deltaTime)
        {
            SetStamina(currentStamina - staminaDrainRate * deltaTime);
        }

        /// <summary>
        /// Nambah stamina langsung dalam jumlah tetap (beda dari regen pasif
        /// yang jalan otomatis tiap frame). Dipanggil item konsumsi macam
        /// Pills/MedicineKit yang punya efek instan ke stamina.
        /// </summary>
        public void RestoreStamina(float amount)
        {
            SetStamina(currentStamina + amount);
        }

        /// <summary>Cek apakah stamina masih cukup untuk sprint/aksi tertentu.</summary>
        public bool HasStamina(float minAmount = 1f)
        {
            return currentStamina > minAmount;
        }

        /// <summary>Dipanggil TemperatureSystem, hazard, atau musuh saat player kena damage.</summary>
        public void TakeDamage(float amount)
        {
            SetHealth(currentHealth - amount);
        }

        /// <summary>Dipanggil saat player istirahat/tidur di shelter, atau item konsumsi yang heal.</summary>
        public void Heal(float amount)
        {
            SetHealth(currentHealth + amount);
        }

        // ============ SETTER PRIVATE - clamp + trigger event + cek kematian ============

        private void SetHunger(float value)
        {
            currentHunger = Mathf.Clamp(value, 0f, maxHunger);
            OnHungerChanged?.Invoke(currentHunger, maxHunger);
        }

        private void SetThirst(float value)
        {
            currentThirst = Mathf.Clamp(value, 0f, maxThirst);
            OnThirstChanged?.Invoke(currentThirst, maxThirst);
        }

        private void SetStamina(float value)
        {
            currentStamina = Mathf.Clamp(value, 0f, maxStamina);
            OnStaminaChanged?.Invoke(currentStamina, maxStamina);
        }

        private void SetHealth(float value)
        {
            currentHealth = Mathf.Clamp(value, 0f, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0f && !IsDead)
            {
                Die();
            }
        }

        private void Die()
        {
            IsDead = true;
            OnPlayerDeath?.Invoke();
            Debug.Log("[PlayerStats] Player meninggal.");
            // TODO: trigger game over UI lewat GameManager
        }
    }
}
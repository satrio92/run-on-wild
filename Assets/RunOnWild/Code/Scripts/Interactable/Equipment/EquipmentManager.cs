// ============================================================
// FILE: EquipmentManager.cs
// ATTACH TO: Player GameObject (butuh reference ke hand socket/transform tangan)
// ============================================================
//
// Mengatur weapon yang dimiliki player dan switching antar weapon.
// Index 0 di list selalu "Unarmed" (tangan kosong, direpresentasikan null),
// weapon yang di-pickup ditambahkan setelahnya.
//
// Switching bisa lewat 2 cara:
// 1. Tombol keyboard (default: Q) - cycle ke weapon berikutnya, wrap-around
// 2. Manual lewat method EquipByIndex(int) - ini yang nanti dipanggil
//    dari tombol di Inventory UI (misal saat klik salah satu weapon di panel).
//    Panel Inventory UI-nya sendiri belum dibuat - method ini sudah siap
//    dipanggil begitu panelnya ada, tinggal hubungkan ke OnClick tombolnya.

using System;
using System.Collections.Generic;
using UnityEngine;
using Game.Utility;

public class EquipmentManager : Game.Utility.Singleton<EquipmentManager>
{
    [Header("References")]
    [Tooltip("Transform titik attach weapon di tangan player (child dari Camera/hand rig).")]
    [SerializeField] private Transform handSocket;
    [Tooltip("Transform acuan buat posisi drop weapon, biasanya sama dengan Camera Player.")]
    [SerializeField] private Transform dropPoint;

    [Header("Input")]
    [SerializeField] private KeyCode switchWeaponKey = KeyCode.Q;
    [SerializeField] private KeyCode dropWeaponKey = KeyCode.G;

    [Header("Drop Settings")]
    [SerializeField] private float dropForwardDistance = 1.5f;
    [SerializeField] private float dropHeightOffset = 1f;

    [Header("Debug - Owned Weapons (bisa dilihat live pas Play Mode)")]
    [SerializeField] private List<WeaponBase> ownedWeapons = new List<WeaponBase>();
    private int currentIndex = 0;

    // UI (misal Inventory panel) subscribe ke ini buat tau weapon mana yang lagi aktif,
    // dan buat update highlight slot yang dipilih. Null berarti Unarmed.
    public event Action<WeaponBase> OnWeaponEquipped;

    // UI subscribe ke ini buat tau kapan ISI list berubah (nambah/drop weapon) -
    // beda dari OnWeaponEquipped yang cuma soal PINDAH slot aktif. UI perlu dua-duanya:
    // ini buat rebuild daftar slot, OnWeaponEquipped buat update highlight slot aktif.
    public event Action OnWeaponListChanged;

    protected override void Awake()
    {
        base.Awake();
        ownedWeapons.Add(null); // slot 0 = Unarmed / tangan kosong
    }

    private float lastUseTime = -999f;

    private void Update()
    {
        if (Input.GetKeyDown(switchWeaponKey))
        {
            CycleNext();
        }

        if (Input.GetKeyDown(dropWeaponKey))
        {
            DropCurrentWeapon();
        }

        // GetMouseButton (bukan GetMouseButtonDown) supaya bisa DITAHAN untuk
        // pemakaian berulang. Klik sekali tetap cuma kena 1x karena cooldown
        // timer di bawah - saat baru ditekan, lastUseTime sudah lama lewat
        // jadi langsung kena sekali, baru nunggu cooldown buat pemakaian berikutnya.
        if (Input.GetMouseButton(0))
        {
            WeaponBase current = GetCurrentWeapon();
            if (current != null && Time.time >= lastUseTime + current.UseCooldown)
            {
                current.Use();
                lastUseTime = Time.time;
            }
        }
    }

    /// <summary>
    /// Dipanggil Weapon.Interact() saat player mengambil weapon baru dari dunia.
    /// weaponInstance di sini adalah object yang SUDAH ADA sebagai child Player
    /// dari awal (nonaktif), bukan prefab yang di-Instantiate baru - sesuai desain
    /// weaponOnPlayer di script Weapon.cs.
    /// </summary>
    public void AddWeapon(WeaponBase weaponInstance)
    {
        if (weaponInstance == null) return;

        foreach (var owned in ownedWeapons)
        {
            if (owned == weaponInstance)
            {
                Debug.Log($"[EquipmentManager] Sudah punya {weaponInstance.WeaponName}, tidak digandakan.");
                EquipByIndex(ownedWeapons.IndexOf(owned));
                return;
            }
        }

        ownedWeapons.Add(weaponInstance);
        Debug.Log($"[EquipmentManager] {weaponInstance.WeaponName} ditambahkan.");
        OnWeaponListChanged?.Invoke();

        // Langsung equip weapon yang baru didapat biar terasa responsif.
        EquipByIndex(ownedWeapons.Count - 1);
    }

    /// <summary>Cycle ke weapon berikutnya di list (wrap-around). Dipanggil tombol Q.</summary>
    public void CycleNext()
    {
        int nextIndex = (currentIndex + 1) % ownedWeapons.Count;
        EquipByIndex(nextIndex);
    }

    /// <summary>
    /// Equip weapon berdasarkan index kepemilikan. Dipanggil dari CycleNext(),
    /// dan nanti bisa dipanggil langsung dari tombol di Inventory UI.
    /// </summary>
    public void EquipByIndex(int index)
    {
        if (index < 0 || index >= ownedWeapons.Count) return;

        if (currentIndex >= 0 && currentIndex < ownedWeapons.Count && ownedWeapons[currentIndex] != null)
        {
            Debug.Log($"[EquipmentManager] Menonaktifkan: {ownedWeapons[currentIndex].name} " +
                $"(InstanceID: {ownedWeapons[currentIndex].GetInstanceID()})");
            ownedWeapons[currentIndex].gameObject.SetActive(false);
        }

        currentIndex = index;

        if (ownedWeapons[currentIndex] != null)
        {
            ownedWeapons[currentIndex].gameObject.SetActive(true);
            Debug.Log($"[EquipmentManager] Mengaktifkan: {ownedWeapons[currentIndex].name} " +
                $"(InstanceID: {ownedWeapons[currentIndex].GetInstanceID()}), " +
                $"activeSelf: {ownedWeapons[currentIndex].gameObject.activeSelf}, " +
                $"activeInHierarchy: {ownedWeapons[currentIndex].gameObject.activeInHierarchy}");
        }

        OnWeaponEquipped?.Invoke(ownedWeapons[currentIndex]);
    }

    public WeaponBase GetCurrentWeapon()
    {
        return ownedWeapons[currentIndex];
    }

    public IReadOnlyList<WeaponBase> GetOwnedWeapons()
    {
        return ownedWeapons;
    }

    /// <summary>
    /// Drop weapon yang sedang aktif sekarang. Dipanggil tombol G.
    /// Weapon di-hapus dari kepemilikan, prefab versi pickup-nya di-Instantiate
    /// ke dunia di depan player, lalu player kembali ke status Unarmed (index 0).
    /// Tidak melakukan apa-apa kalau sedang Unarmed (tidak ada yang bisa di-drop).
    /// </summary>
    public void DropCurrentWeapon()
    {
        WeaponBase current = ownedWeapons[currentIndex];
        if (current == null)
        {
            Debug.Log("[EquipmentManager] Tidak ada weapon aktif untuk di-drop (sedang Unarmed).");
            return;
        }

        if (current.PickupPrefab != null)
        {
            Transform origin = dropPoint != null ? dropPoint : transform;
            Vector3 spawnPos = origin.position
                + origin.forward * dropForwardDistance
                + Vector3.up * dropHeightOffset;

            GameObject spawned = Instantiate(current.PickupPrefab, spawnPos, Quaternion.identity);

            // Pastikan reference weaponOnPlayer di object yang baru di-spawn ini
            // benar-benar nunjuk ke instance scene yang sama (current), bukan
            // apapun yang tersimpan di prefab asset - itu sumber bug sebelumnya.
            Weapon spawnedWeapon = spawned.GetComponent<Weapon>();
            if (spawnedWeapon != null)
            {
                spawnedWeapon.SetWeaponOnPlayer(current.gameObject);
            }

            Debug.Log($"[EquipmentManager] {current.WeaponName} di-drop ke dunia.");
        }
        else
        {
            Debug.LogWarning($"[EquipmentManager] {current.WeaponName} tidak punya Pickup Prefab, " +
                "weapon hilang tanpa muncul lagi di dunia.");
        }

        current.gameObject.SetActive(false);
        ownedWeapons.RemoveAt(currentIndex);
        OnWeaponListChanged?.Invoke();

        // PENTING: currentIndex harus di-reset dulu SEBELUM manggil EquipByIndex(0),
        // soalnya EquipByIndex mengecek ownedWeapons[currentIndex] (index LAMA) buat
        // nonaktifin weapon sebelumnya - kalau list udah mengecil duluan dari RemoveAt
        // tapi currentIndex masih nilai lama, itu bisa jadi index di luar batas list
        // yang baru dan bikin ArgumentOutOfRangeException.
        currentIndex = 0;
        EquipByIndex(0);
    }
}
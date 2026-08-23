// ============================================================
// FILE: WeaponBase.cs
// ATTACH TO: Prefab versi "Held" tiap weapon (misal Axe_Held)
// ============================================================
//
// Base class buat semua weapon. Sama konsepnya kayak InteractableBase -
// jadi kontrak yang wajib dipenuhi tiap jenis weapon (Axe, Knife, dst),
// EquipmentManager cukup kerja lewat tipe WeaponBase ini, nggak perlu
// tau detail tiap jenis weapon satu-satu.
//
// UPDATE: nambah field `icon` - dipakai RadialWeaponUI buat nampilin
// gambar weapon di tiap slot wheel. Isi manual di Inspector tiap prefab
// Held (drag sprite icon-nya). Boleh dibiarin kosong sementara kalau
// belum ada asset icon-nya - slot bakal nampilin cuma teks nama weapon
// (WeaponSlotUI.Setup() sudah handle iconSprite == null).

using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Weapon Info")]
    [SerializeField] private string weaponName = "Weapon";
    [SerializeField] private int damage = 10;
    [SerializeField] private Sprite icon;

    [Header("Drop Settings")]
    [Tooltip("Drag prefab versi PICKUP (misal Pickup_HuntingAxe) - dipakai saat weapon ini di-drop, biar muncul lagi di dunia.")]
    [SerializeField] private GameObject pickupPrefab;

    public string WeaponName => weaponName;
    public int Damage => damage;
    public Sprite Icon => icon;
    public GameObject PickupPrefab => pickupPrefab;

    /// <summary>
    /// Dipanggil saat player menggunakan/menyerang pakai weapon ini
    /// (nanti dipanggil dari input serang, misal klik kiri mouse).
    /// Tiap jenis weapon implement logic-nya sendiri di sini.
    /// </summary>
    public abstract void Use();
}
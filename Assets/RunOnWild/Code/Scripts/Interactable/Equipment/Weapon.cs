// ============================================================
// FILE: Weapon.cs
// ATTACH TO: Prefab versi dunia/pickup tiap weapon (misal Axe_Pickup)
// ============================================================
//
// UPDATE: sebelumnya langsung SetActive(true) ke weaponOnPlayer secara
// mandiri - ini bikin EquipmentManager nggak pernah tau weapon ini aktif,
// jadi switching (tombol Q) nggak akan sinkron begitu ada weapon ke-2.
// Sekarang serahkan pengaturan aktif/nonaktif ke EquipmentManager,
// biar semua weapon settingnya terpusat di satu tempat.

using UnityEngine;

public abstract class Weapon : InteractableBase
{
    [SerializeField] protected GameObject weaponOnPlayer;

    public override void Interact()
    {
        Debug.Log("Interact() di Weapon jalan: " + gameObject.name);

        WeaponBase weaponBase = weaponOnPlayer.GetComponent<WeaponBase>();
        if (weaponBase != null)
        {
            EquipmentManager.Instance.AddWeapon(weaponBase);
        }
        else
        {
            // Fallback kalau weaponOnPlayer belum punya script WeaponBase/Axe -
            // tetap nyalain manual biar nggak diem aja tanpa reaksi.
            Debug.LogWarning($"[Weapon] {weaponOnPlayer.name} belum punya component WeaponBase.");
            weaponOnPlayer.SetActive(true);
        }

        DestroySelf();
    }

    protected virtual void DestroySelf()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// Dipanggil EquipmentManager tepat setelah Instantiate prefab pickup ini
    /// (misal saat drop weapon). Prefab asset kadang punya reference weaponOnPlayer
    /// yang salah/nunjuk ke asset lain, bukan instance yang benar di scene -
    /// method ini memastikan reference selalu benar dengan cara di-set ulang
    /// secara langsung dari kode, bukan mengandalkan apa yang tersimpan di prefab.
    /// </summary>
    public void SetWeaponOnPlayer(GameObject correctWeaponOnPlayer)
    {
        weaponOnPlayer = correctWeaponOnPlayer;
    }
}
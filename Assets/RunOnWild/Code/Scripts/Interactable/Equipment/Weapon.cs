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
//
// FIX (tooltip nyangkut setelah pickup): Destroy(gameObject) itu TIDAK
// instant - object baru benar-benar hilang di akhir frame, bukan langsung
// pas baris Destroy() dieksekusi. Akibatnya, pengecekan "masih valid?" di
// PlayerInteraction.cs yang jalan tepat setelah Interact() masih melihat
// object ini hidup & isInteractable == true, jadi ShowTooltip() sempat
// kepanggil lagi sebelum object beneran hancur. isInteractable = false
// sekarang di-set duluan secara SYNCHRONOUS (langsung update, tidak
// nunggu end-of-frame seperti Destroy), supaya pengecekan tersebut
// langsung akurat di frame yang sama.

using UnityEngine;

public abstract class Weapon : InteractableBase
{
    [SerializeField] protected GameObject weaponOnPlayer;

    public override void Interact()
    {
        Debug.Log("Interact() di Weapon jalan: " + gameObject.name);

        // Set duluan sebelum DestroySelf() - ini yang bikin pengecekan
        // stillValid di PlayerInteraction.cs langsung akurat di frame yang
        // sama, karena field biasa (beda dengan Destroy()) langsung ke-apply
        // tanpa delay end-of-frame.
        isInteractable = false;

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
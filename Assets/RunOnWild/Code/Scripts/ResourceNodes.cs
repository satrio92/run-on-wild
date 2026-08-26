// ============================================================
// FILE: ResourceNode.cs
// ATTACH TO: Object resource apa pun (pohon buah, sumber air, pohon buat ditebang, dll)
// ============================================================
//
// Extend InteractableBase (bukan interface terpisah) supaya konsisten
// sama arsitektur yang sudah ada: outline hover, tooltip UI, dan
// isInteractable toggle semua otomatis kepakai dari base class.
//
// Data identitas (nama, deskripsi, prompt) tetap di InteractableData (ScriptableObject)
// biar template itu tetap generic dan reusable ke project lain.
// Data spesifik gameplay (tipe resource, jumlah) ditaruh di sini karena
// itu logic yang cuma relevan buat resource, bukan interactable pada umumnya.
//
// UPDATE (consume mode - InstantConsume vs Pickup):
// - Sebelumnya SEMUA non-Water item otomatis masuk inventory. Sekarang
//   dipisah lewat field baru "consumeMode":
//     - InstantConsume: efeknya langsung diterapkan ke PlayerStats saat
//       itu juga (persis kayak Water), item TIDAK masuk inventory sama
//       sekali. Cocok buat tanaman liar yang "dimakan di tempat".
//       Efeknya dibaca dari ConsumableData (data.healthAmount, dst) -
//       assign field "data" di InteractableBase dengan asset ConsumableData,
//       bukan InteractableData polos, kalau mode ini dipakai.
//     - Pickup: perilaku lama, masuk ke PlayerInventory lewat AddToInventory(),
//       dimakan/dipakai belakangan dari UI inventory.
// - resourceType = Food dikembalikan ke enum sebagai placeholder generic
//   buat node yang InstantConsume - karena node itu gak pernah masuk
//   inventory, dia gak butuh identitas item yang spesifik. Kalau mau bikin
//   banyak macam tanaman liar instant-eat dengan efek beda-beda, cukup bikin
//   banyak ConsumableData asset beda (efeknya beda), assign resourceType = Food
//   ke semuanya, gak perlu nambah value baru di enum tiap kali.
// - Apple/RawMeat/Pills/MedicineKit tetap ada di enum karena mereka BUTUH
//   identitas spesifik - mode mereka Pickup, harus kebeda-bedain di
//   inventory (icon/nama/jumlah masing-masing).
//
// UPDATE (item-based inventory, sebelumnya):
// - Water TETAP spesial: langsung diminum di tempat, tidak pernah masuk
//   inventory sama sekali.
// - Mekanik racun (isPoisonous) TETAP trigger pas dipetik/diinteraksi,
//   berlaku untuk KEDUA mode (InstantConsume maupun Pickup) - kalau
//   beracun, damage langsung dan item TIDAK masuk inventory / TIDAK
//   diterapkan efeknya sama sekali.
//
// UPDATE (fix, dari sebelumnya):
// - Water: tidak pernah habis, tidak masuk depletion/respawn logic sama sekali.
// - SetAvailable() mematikan Collider, bukan cuma Renderer, supaya object
//   yang lagi "habis" benar-benar tidak bisa di-raycast/di-interact.
// - enableRespawn = false berarti Destroy(gameObject) secara permanen
//   (dipakai untuk log/kayu dan buah individual yang tidak respawn).

using System.Collections;
using UnityEngine;
using Game.Stats;

public enum ResourceType
{
    Water,
    Wood,
    Food,        // placeholder generic buat node InstantConsume (gak masuk inventory)
                 // JANGAN dipakai buat item Pickup - lihat CookedMeat/LargeFoodCan/
                 // EnergyBar di bawah buat pattern yang benar buat item pickup.
    Apple,
    RawMeat,
    CookedMeat,
    LargeFoodCan,
    EnergyBar,
    Pills,
    MedicineKit,

    // crafting ingredients (baru)
    Stone,
    Leather,

    // crafting results (baru)
    Bandage,
    StoneAxe,
    CampfireKit
}

public enum ConsumeMode
{
    Pickup,         // masuk PlayerInventory, dipakai/dimakan belakangan dari UI
    InstantConsume  // efek langsung ke PlayerStats saat interact, tidak masuk inventory
}

public class ResourceNodes : InteractableBase
{
    [Header("Resource Settings")]
    [SerializeField] private ResourceType resourceType = ResourceType.Wood;
    [Tooltip("Pickup = masuk inventory (butuh resourceType spesifik buat identitas). " +
             "InstantConsume = efek langsung ke PlayerStats, tidak masuk inventory " +
             "(baca efeknya dari ConsumableData di field 'Data' InteractableBase).")]
    [SerializeField] private ConsumeMode consumeMode = ConsumeMode.Pickup;
    [Tooltip("Jumlah item yang masuk inventory (mode Pickup). Diabaikan kalau " +
             "mode InstantConsume - efeknya dari ConsumableData, bukan dari sini.")]
    [SerializeField] private float amount = 20f;

    [Header("Poison Settings (khusus item makanan)")]
    [Tooltip("Kalau dicentang, resource ini BERACUN - berlaku pas diinteraksi, di KEDUA " +
             "consume mode: Health berkurang dan item/efek TIDAK diterapkan sama sekali. " +
             "Sengaja tidak ada tanda visual/tooltip yang membedakan dari makanan aman, " +
             "supaya merepresentasikan skill survival 'mengenali tanaman aman vs beracun'.")]
    [SerializeField] private bool isPoisonous = false;
    [SerializeField] private float poisonDamage = 15f;

    [Header("Respawn Settings")]
    [Tooltip("Kalau dicentang, resource ini muncul lagi setelah beberapa waktu (cocok untuk " +
             "buah di bush/pohon). Kalau tidak dicentang, resource akan Destroy() permanen " +
             "sekali diambil (cocok untuk log/kayu dan buah individual). Field ini diabaikan " +
             "untuk resourceType = Water, karena air tidak pernah habis sama sekali.")]
    [SerializeField] private bool enableRespawn = true;
    [SerializeField] private float respawnTime = 30f;

    [Header("Optional: Visual saat resource habis")]
    [Tooltip("Object yang dinonaktifkan/aktifkan saat resource habis/respawn, misal mesh buah di pohon.")]
    [SerializeField] private GameObject visualToHide;

    public override void Interact()
    {
        if (!isInteractable) return;

        if (resourceType == ResourceType.Water)
        {
            PlayerStats.Instance.Drink(amount);
            // Air tidak pernah habis - stop di sini, jangan masuk ke
            // depletion/respawn logic di bawah sama sekali.
            return;
        }

        if (isPoisonous)
        {
            PlayerStats.Instance.TakeDamage(poisonDamage);
            Debug.Log($"[ResourceNode] {gameObject.name} ternyata beracun! -{poisonDamage} Health.");
            // Sengaja TIDAK menerapkan efek/menambah inventory - kena
            // racunnya doang, item/efeknya batal.
        }
        else if (consumeMode == ConsumeMode.InstantConsume)
        {
            ApplyInstantConsume();
        }
        else
        {
            AddToInventory(resourceType, amount);
        }

        if (enableRespawn)
        {
            SetAvailable(false);
            StartCoroutine(RespawnRoutine());
        }
        else
        {
            // Permanen - dipakai untuk log/kayu dan buah individual yang
            // tidak pernah muncul lagi setelah diambil.
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Terapkan efek ConsumableData langsung ke PlayerStats (mode InstantConsume).
    /// Field "data" (dari InteractableBase) harus di-assign dengan asset
    /// ConsumableData, bukan InteractableData polos, kalau mode ini dipakai -
    /// kalau bukan, efeknya di-skip dengan warning.
    /// </summary>
    private void ApplyInstantConsume()
    {
        ConsumableData consumable = data as ConsumableData;
        if (consumable == null)
        {
            Debug.LogWarning($"[ResourceNode] {gameObject.name} pakai ConsumeMode.InstantConsume " +
                              "tapi field 'Data' bukan ConsumableData - efek dilewati.");
            return;
        }

        if (consumable.hungerAmount != 0f) PlayerStats.Instance.Eat(consumable.hungerAmount);
        if (consumable.thirstAmount != 0f) PlayerStats.Instance.Drink(consumable.thirstAmount);
        if (consumable.healthAmount != 0f) PlayerStats.Instance.Heal(consumable.healthAmount);
        if (consumable.staminaAmount != 0f) PlayerStats.Instance.RestoreStamina(consumable.staminaAmount);
    }

    // Prompt tetap ambil dari data.interactPrompt (default InteractableBase).
    // Fallback "Sedang habis..." di bawah praktis jadi dead code sekarang,
    // karena Collider ikut dimatikan di SetAvailable() - raycast PlayerInteraction
    // tidak akan pernah kena object ini selama isInteractable == false. Tetap
    // dibiarkan sebagai jaga-jaga kalau suatu saat Collider sengaja dibiarkan aktif.
    public override string GetInteractPrompt()
    {
        if (!isInteractable)
        {
            return "Sedang habis...";
        }
        return base.GetInteractPrompt();
    }

    private void SetAvailable(bool value)
    {
        isInteractable = value;

        // Collider ikut dimatikan, bukan cuma Renderer - supaya raycast di
        // PlayerInteraction benar-benar tidak bisa kena object ini selagi
        // cooldown. Sebelumnya Collider tetap aktif walau Renderer mati,
        // sehingga currentTarget masih ke-assign ke object ini dan tooltip
        // "Sedang habis" tetap muncul.
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = value;
        }

        if (visualToHide != null)
        {
            visualToHide.SetActive(value);
        }
        else
        {
            // Fallback untuk kasus mesh menempel LANGSUNG di object yang sama dengan
            // script ini (tidak ada child terpisah) - misal tiap buah blueberry individual.
            // Sembunyikan lewat Renderer.enabled, BUKAN SetActive ke GameObject ini sendiri,
            // supaya coroutine RespawnRoutine di bawah tetap jalan walau resource "tersembunyi".
            // SetActive(false) ke diri sendiri akan menghentikan semua coroutine di GameObject
            // ini, sehingga resource tidak akan pernah muncul lagi otomatis.
            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                rend.enabled = value;
            }
        }
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnTime);
        SetAvailable(true);
    }

    private void AddToInventory(ResourceType type, float qty)
    {
        PlayerInventory.Instance.AddItem(type, Mathf.RoundToInt(qty));
    }
}
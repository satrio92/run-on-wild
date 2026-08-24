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
// UPDATE (fix):
// - Water: tidak pernah habis, tidak masuk depletion/respawn logic sama sekali.
// - Food/Wood: SetAvailable() sekarang juga mematikan Collider, bukan cuma
//   Renderer, supaya object yang lagi "habis" benar-benar tidak bisa
//   di-raycast/di-interact (sebelumnya tooltip "Sedang habis" masih muncul
//   karena Collider tetap aktif walau Renderer sudah mati).
// - enableRespawn = false sekarang benar-benar Destroy(gameObject) secara
//   permanen (dipakai untuk log/kayu dan buah individual yang tidak respawn),
//   bukan cuma disembunyikan lewat SetAvailable(false).

using System.Collections;
using UnityEngine;
using Game.Stats;

public enum ResourceType
{
    Food,
    Water,
    Wood
}

public class ResourceNodes : InteractableBase
{
    [Header("Resource Settings")]
    [SerializeField] private ResourceType resourceType = ResourceType.Food;
    [SerializeField] private float amount = 20f;

    [Header("Poison Settings (khusus resourceType = Food)")]
    [Tooltip("Kalau dicentang, resource ini BERACUN - dimakan akan mengurangi Health, " +
             "bukan mengisi Hunger. Sengaja tidak ada tanda visual/tooltip yang membedakan " +
             "dari makanan aman, supaya merepresentasikan skill survival 'mengenali tanaman " +
             "aman vs beracun' - player harus belajar dari pengalaman/observasi, bukan diberi tahu sistem.")]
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

        switch (resourceType)
        {
            case ResourceType.Food:
                if (isPoisonous)
                {
                    PlayerStats.Instance.TakeDamage(poisonDamage);
                    Debug.Log($"[ResourceNode] {gameObject.name} ternyata beracun! -{poisonDamage} Health.");
                }
                else
                {
                    PlayerStats.Instance.Eat(amount);
                }
                break;

            case ResourceType.Water:
                PlayerStats.Instance.Drink(amount);
                // Air tidak pernah habis - stop di sini, jangan masuk ke
                // depletion/respawn logic di bawah sama sekali.
                return;

            case ResourceType.Wood:
                AddToInventory(resourceType, amount);
                break;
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
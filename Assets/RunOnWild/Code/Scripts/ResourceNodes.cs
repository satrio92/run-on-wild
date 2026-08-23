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
    [Tooltip("Kalau dicentang, resource ini muncul lagi setelah beberapa waktu. " +
             "Cocok untuk sumber air/tumbuhan yang realistis tidak habis permanen.")]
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
                break;

            case ResourceType.Wood:
                AddToInventory(resourceType, amount);
                break;
        }

        SetAvailable(false);

        if (enableRespawn)
        {
            StartCoroutine(RespawnRoutine());
        }
    }

    // Prompt tetap ambil dari data.interactPrompt (default InteractableBase),
    // jadi nggak perlu override GetInteractPrompt() kecuali nanti butuh teks dinamis,
    // misal "Sudah habis, tunggu tumbuh lagi" saat isInteractable == false.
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
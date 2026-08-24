// ============================================================
// FILE: ChoppableTree.cs
// ATTACH TO: Object pohon yang bisa ditebang
// ============================================================
//
// Alur baru:
// 1. Player klik kiri (sambil pegang Hunting Axe) berkali-kali sampai chopsRequired terpenuhi
// 2. Setelah chop terakhir, pohon animasi tumbang (rotasi ke tanah)
// 3. Setelah animasi tumbang SELESAI, prefab Log di-spawn di posisi itu,
//    lalu pohon ini (GameObject-nya sendiri) langsung dihancurkan.
// 4. Gather kayu sekarang jadi tanggung jawab object Log yang baru muncul
//    (pakai ResourceNode dengan Resource Type = Wood), BUKAN lagi bagian
//    dari ChoppableTree ini.
//
// Nama class sengaja "ChoppableTree" bukan "Tree" karena UnityEngine
// sudah punya class bawaan bernama Tree (dipakai di Terrain), biar
// tidak bentrok/membingungkan.

using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ChoppableTree : InteractableBase
{
    [Header("Chopping Settings")]
    [SerializeField] private int chopsRequired = 3;
    [SerializeField] private int currentChops = 0;

    [Header("Fall Animation")]
    [SerializeField] private float fallDuration = 1.2f;
    [Tooltip("Sudut jatuh dalam derajat, arah rotasi sumbu X lokal pohon.")]
    [SerializeField] private float fallAngle = 90f;

    [Header("Log Spawn")]
    [Tooltip("Prefab Log yang akan muncul menggantikan pohon setelah tumbang.")]
    [SerializeField] private GameObject logPrefab;
    [Tooltip("Jeda (detik) sebelum pohon hilang setelah Log muncul - kasih waktu " +
             "sebentar biar transisi tidak terlalu tiba-tiba/kaget.")]
    [SerializeField] private float delayBeforeDestroy = 0.3f;

    private bool isFalling = false;

    public int ChopsRequired => chopsRequired;

    // Event buat UI (misal progress bar box) subscribe - kasih tau progress chop
    // berubah, dan kasih tau kalau pohon ini sudah selesai/hancur (biar UI ikut ditutup).
    public event System.Action<int, int> OnChopProgressChanged; // current, max
    public event System.Action OnTreeFelled;

    public override void Interact()
    {
        // E tidak lagi dipakai untuk apapun di pohon - baik nebang maupun gather.
        // Nebang HARUS lewat Chop() (klik kiri + pegang axe), gather kayu sekarang
        // di object Log terpisah yang muncul setelah pohon tumbang.
        if (isFalling) return;

        Debug.Log("[ChoppableTree] Butuh Hunting Axe - klik kiri sambil pegang axe untuk menebang.");
    }

    /// <summary>
    /// Dipanggil HuntingAxeHeld.Use() (klik kiri mouse) saat raycast axe kena pohon ini.
    /// </summary>
    public void Chop()
    {
        if (isFalling) return;

        WeaponBase current = EquipmentManager.Instance.GetCurrentWeapon();
        if (!(current is HuntingAxeHeld))
        {
            Debug.Log("[ChoppableTree] Tidak bisa menebang tanpa Hunting Axe di tangan.");
            return;
        }

        HandleChop();
    }

    public override string GetInteractPrompt()
    {
        if (isFalling)
        {
            return "...";
        }

        return $"Klik kiri (pegang Axe) untuk menebang ({currentChops}/{chopsRequired})";
    }

    private void HandleChop()
    {
        currentChops++;
        Debug.Log($"[ChoppableTree] Chop {currentChops}/{chopsRequired}");
        OnChopProgressChanged?.Invoke(currentChops, chopsRequired);

        if (currentChops >= chopsRequired)
        {
            StartCoroutine(FellTree());
        }
    }

    private IEnumerator FellTree()
    {
        isFalling = true;

        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(fallAngle, 0f, 0f);

        float elapsed = 0f;
        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fallDuration;
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, t);
            yield return null;
        }

        transform.rotation = endRotation;
        Debug.Log("[ChoppableTree] Pohon tumbang.");

        OnTreeFelled?.Invoke();

        if (logPrefab != null)
        {
            Instantiate(logPrefab, transform.position, transform.rotation);
        }
        else
        {
            Debug.LogWarning("[ChoppableTree] Log Prefab belum di-assign, tidak ada log yang muncul.");
        }

        if (delayBeforeDestroy > 0f)
        {
            yield return new WaitForSeconds(delayBeforeDestroy);
        }

        Destroy(gameObject);
    }
}
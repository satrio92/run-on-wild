// ============================================================
// FILE: WeaponBase.cs
// ATTACH TO: Prefab versi "Held" tiap weapon (misal Axe_Held)
// ============================================================
//
// Base class buat semua weapon. Sama konsepnya kayak InteractableBase -
// jadi kontrak yang wajib dipenuhi tiap jenis weapon (Axe, Knife, dst),
// EquipmentManager cukup kerja lewat tipe WeaponBase ini, nggak perlu
// tau detail tiap jenis weapon satu-satu.

using System.Collections;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Weapon Info")]
    [SerializeField] private string weaponName = "Weapon";
    [SerializeField] private int damage = 10;

    [Header("Drop Settings")]
    [Tooltip("Drag prefab versi PICKUP (misal Pickup_HuntingAxe) - dipakai saat weapon ini di-drop, biar muncul lagi di dunia.")]
    [SerializeField] private GameObject pickupPrefab;

    [Header("UI Display")]
    [Tooltip("Icon yang ditampilkan di slot UI (Radial Weapon panel, dll). Bisa dikosongkan dulu kalau belum ada asset icon.")]
    [SerializeField] private Sprite icon;

    [Header("Swing Animation (Procedural)")]
    [Tooltip("Dipake buat weapon dengan gerakan ayun/rotasi, misal Axe.")]
    [SerializeField] private float swingDuration = 0.2f;
    [SerializeField] private Vector3 swingRotationOffset = new Vector3(-60f, 0f, 0f);

    [Header("Thrust Animation (Procedural)")]
    [Tooltip("Dipake buat weapon dengan gerakan jab/tusuk maju-mundur, misal Knife & Spear.")]
    [SerializeField] private float thrustOutDuration = 0.08f;
    [SerializeField] private float thrustBackDuration = 0.15f;
    [SerializeField] private Vector3 thrustOffset = new Vector3(0f, -0.08f, 0.2f); // Y negatif = turun dikit, Z dikecilin
    [SerializeField] private Vector3 thrustRotationOffset = new Vector3(15f, 0f, 0f); // tilt nunduk pas thrust
    [SerializeField] private float anticipationOffset = 0.05f;

    [Header("Use Settings")]
    [Tooltip("Jeda minimum (detik) antar pemakaian - berlaku juga saat tombol ditahan terus-menerus.")]
    [SerializeField] private float useCooldown = 0.5f;
    public float UseCooldown => useCooldown;

    public string WeaponName => weaponName;
    public int Damage => damage;
    public GameObject PickupPrefab => pickupPrefab;
    public Sprite Icon => icon;

    /// <summary>
    /// Dipanggil saat player menggunakan/menyerang pakai weapon ini
    /// (nanti dipanggil dari input serang, misal klik kiri mouse).
    /// Tiap jenis weapon implement logic-nya sendiri di sini.
    /// </summary>
    public abstract void Use();

    /// <summary>
    /// Animasi swing sederhana pakai rotasi procedural (bukan animation clip import).
    /// Panggil ini dari dalam Use() di subclass kalau weapon itu butuh gerakan ayun (misal Axe).
    /// </summary>
    protected void PlaySwingAnimation()
    {
        StopAllCoroutines(); // biar gak numpuk kalau diklik cepat berkali-kali
        StartCoroutine(SwingRoutine());
    }

    /// <summary>
    /// Animasi thrust/jab procedural dengan anticipation + easing - weapon narik dikit ke
    /// belakang, nge-thrust cepet ke depan (ease-out), lalu balik pelan-pelan (ease-in).
    /// Panggil ini dari dalam Use() di subclass kalau weapon itu butuh gerakan tusuk/dorong
    /// (misal Knife jarak pendek & cepat, Spear jarak lebih jauh).
    /// </summary>
    protected void PlayThrustAnimation()
    {
        StopAllCoroutines(); // biar gak numpuk kalau diklik cepat berkali-kali
        StartCoroutine(ThrustRoutine());
    }

    private IEnumerator SwingRoutine()
    {
        Quaternion startRot = transform.localRotation;
        Quaternion swungRot = startRot * Quaternion.Euler(swingRotationOffset);

        float half = swingDuration / 2f;
        float elapsed = 0f;

        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(startRot, swungRot, elapsed / half);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < half)
        {
            elapsed += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(swungRot, startRot, elapsed / half);
            yield return null;
        }

        transform.localRotation = startRot;
    }

    private IEnumerator ThrustRoutine()
    {
        Vector3 startPos = transform.localPosition;
        Quaternion startRot = transform.localRotation;

        Vector3 pullBackPos = startPos - new Vector3(0f, 0f, anticipationOffset);
        Vector3 thrustPos = startPos + thrustOffset;
        Quaternion thrustRot = startRot * Quaternion.Euler(thrustRotationOffset);

        float anticipationDuration = 0.04f;
        float elapsed = 0f;
        while (elapsed < anticipationDuration)
        {
            elapsed += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, pullBackPos, elapsed / anticipationDuration);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < thrustOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / thrustOutDuration;
            t = 1f - Mathf.Pow(1f - t, 3f);
            transform.localPosition = Vector3.Lerp(pullBackPos, thrustPos, t);
            transform.localRotation = Quaternion.Slerp(startRot, thrustRot, t);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < thrustBackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / thrustBackDuration;
            t = t * t;
            transform.localPosition = Vector3.Lerp(thrustPos, startPos, t);
            transform.localRotation = Quaternion.Slerp(thrustRot, startRot, t);
            yield return null;
        }

        transform.localPosition = startPos;
        transform.localRotation = startRot;
    }
}
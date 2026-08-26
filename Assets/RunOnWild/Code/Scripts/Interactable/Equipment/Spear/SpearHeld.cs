// ============================================================
// FILE: SpearHeld.cs
// ATTACH TO: Object SpearOnHand (child dari Weapons di Player)
// ============================================================

using UnityEngine;

public class SpearHeld : WeaponBase
{
    [Header("Spear Specific")]
    [Tooltip("Jarak jangkauan thrust - lebih jauh dari knife karena spear itu senjata jarak menengah.")]
    [SerializeField] private float attackRange = 2.5f;

    public override void Use()
    {
        PlayThrustAnimation();

        Camera cam = Camera.main;
        if (cam == null) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, attackRange))
        {
            // TODO: ganti Debug.Log ini kalau Animal script udah ada
            // Contoh nanti: hit.collider.GetComponentInParent<Animal>()?.TakeDamage(Damage);
            Debug.Log($"[SpearHeld] Kena {hit.collider.name} - Damage: {Damage}");
        }
    }
}
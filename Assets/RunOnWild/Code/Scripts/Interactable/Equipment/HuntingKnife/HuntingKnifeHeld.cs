// ============================================================
// FILE: HuntingKnifeHeld.cs
// ATTACH TO: KnifeOnHand (child dari Weapons di Player)
// ============================================================

using UnityEngine;

public class HuntingKnifeHeld : WeaponBase
{
    [Header("Knife Specific")]
    [Tooltip("Jarak jangkauan jab - pendek karena knife itu senjata jarak dekat.")]
    [SerializeField] private float attackRange = 1.5f;

    public override void Use()
    {
        PlayThrustAnimation();

        Camera cam = Camera.main;
        if (cam == null) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, attackRange))
        {
            // TODO: ganti Debug.Log ini kalau Animal script udah ada
            // Contoh nanti: hit.collider.GetComponentInParent<Animal>()?.TakeDamage(Damage);
            Debug.Log($"[HuntingKnifeHeld] Kena {hit.collider.name} - Damage: {Damage}");
        }
    }
}
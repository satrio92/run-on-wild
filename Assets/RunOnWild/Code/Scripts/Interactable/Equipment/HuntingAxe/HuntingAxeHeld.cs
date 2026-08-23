// ============================================================
// FILE: Axe.cs
// ATTACH TO: Prefab Axe_Held
// ============================================================

using UnityEngine;

public class HuntingAxeHeld : WeaponBase
{
    [Header("Axe Specific")]
    [Tooltip("Kalau nanti mau axe mempercepat proses chop tree, dipakai di sini.")]
    [SerializeField] private float chopBonusMultiplier = 1f;

    public override void Use()
    {
        Debug.Log($"[HuntingAxeHeld] {WeaponName} digunakan (Damage: {Damage}).");
        // TODO: logic serangan (raycast damage ke target di depan player),
        // atau nanti bisa nyambung ke ChoppableTree buat bonus kecepatan chop.
    }
}
// ============================================================
// FILE: SpearHeld.cs
// ATTACH TO: Object SpearOnHand (child dari Weapons di Player)
// ============================================================

using UnityEngine;

public class SpearHeld : WeaponBase
{
    public override void Use()
    {
        Debug.Log($"[SpearHeld] {WeaponName} digunakan (Damage: {Damage}).");
        // TODO: logic serangan jarak dekat/lempar, dsb.
    }
}
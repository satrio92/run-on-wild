// ============================================================
// FILE: HuntingKnifeHeld.cs
// ATTACH TO: Object KnifeOnHand (child dari Weapons di Player)
// ============================================================

using UnityEngine;

public class HuntingKnifeHeld : WeaponBase
{
    public override void Use()
    {
        Debug.Log($"[HuntingKnifeHeld] {WeaponName} digunakan (Damage: {Damage}).");
        // TODO: logic serangan/skinning, dsb.
    }
}
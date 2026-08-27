// ============================================================
// FILE: WeaponInfoData.cs
// ============================================================

using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponInfo", menuName = "Guidebook/Weapon Info")]
public class WeaponInfoData : ScriptableObject
{
    public string weaponName;
    public Sprite icon;
    [TextArea(2, 4)] public string description; // kegunaan weapon-nya
}
// ============================================================
// FILE: GuidebookEntryUI.cs
// ATTACH TO: prefab entry (dipake buat Weapon & Resource - keduanya sama bentuk: icon + nama + deskripsi)
// ============================================================

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GuidebookEntryUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;

    public void SetWeapon(WeaponInfoData data)
    {
        icon.sprite = data.icon;
        nameText.text = data.weaponName;
        descriptionText.text = data.description;
    }

    public void SetResource(ResourceInfoData data)
    {
        icon.sprite = data.icon;
        nameText.text = data.resourceName;
        // Gabungin deskripsi + efek jadi satu teks, atau pisah ke Text lain kalau lo mau field terpisah
        descriptionText.text = string.IsNullOrEmpty(data.effectText)
            ? data.description
            : $"{data.description}\n<color=#7CFC00>{data.effectText}</color>";
    }
}
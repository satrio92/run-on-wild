// ============================================================
// FILE: WeaponSlotUI.cs
// ATTACH TO: Prefab 1 slot weapon (lihat detail struktur di panduan setup)
// ============================================================

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponSlotUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private Image icon;
    [SerializeField] private Button button;
    [SerializeField] private Image background;

    [Header("Highlight Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color activeColor = new Color(1f, 0.85f, 0.3f);

    private int slotIndex;

    /// <summary>
    /// Dipanggil RadialWeaponUI/WeaponUI saat slot ini pertama kali dibuat.
    /// iconSprite boleh null (misal untuk slot Unarmed) - icon Image akan disembunyikan otomatis.
    /// </summary>
    public void Setup(int index, string weaponName, Sprite iconSprite, System.Action<int> onClick)
    {
        slotIndex = index;

        if (label != null)
        {
            label.text = weaponName;
        }

        if (icon != null)
        {
            icon.sprite = iconSprite;
            icon.enabled = iconSprite != null;
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick(slotIndex));
        }
    }

    public void SetHighlight(bool isActive)
    {
        if (background != null)
        {
            background.color = isActive ? activeColor : normalColor;
        }
    }
}
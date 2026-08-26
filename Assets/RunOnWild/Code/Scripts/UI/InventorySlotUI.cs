// ============================================================
// FILE: InventorySlotUI.cs
// ATTACH TO: tiap prefab "InventorySlot" di dalam grid
// ============================================================
//
// Representasi 1 kotak slot di UI inventory. Tugasnya cuma nampilin
// icon + jumlah item, gak nyimpen data apapun sendiri - semua data
// datang dari PlayerInventory lewat InventoryUI.
//
// STRUKTUR GAMEOBJECT YANG DIHARAPKAN (prefab InventorySlot):
//   InventorySlot (root, ada Image buat background kotak)
//   |- Icon   (child, Image, buat sprite item)
//   |- Count  (child, TextMeshProUGUI, buat angka jumlah)
//
// Kalau field icon/countText gak di-assign manual di Inspector,
// script ini bakal coba cari otomatis lewat nama child "Icon"/"Count".

using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Game.Utility;

namespace Game.UI
{
    public class InventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Refs (opsional, auto-assign kalau kosong)")]
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI countText;

        // Data yang lagi ditampilin slot ini sekarang - dipakai buat tooltip
        // pas di-hover. Slot sendiri gak tau nama/deskripsi item, cuma
        // nyimpen ResourceType + jumlahnya, sisanya urusan InventoryUI.
        public ResourceType ItemType { get; private set; }
        public int ItemAmount { get; private set; }
        public bool HasItem { get; private set; }

        // InventoryUI subscribe ke ini buat tau kapan harus munculin/
        // nyembunyiin tooltip, dan kapan slot ini diklik (buat pakai/makan item).
        public event Action<InventorySlotUI> OnSlotHoverEnter;
        public event Action<InventorySlotUI> OnSlotHoverExit;
        public event Action<InventorySlotUI> OnSlotClicked;

        private void Awake()
        {
            if (icon == null)
            {
                var iconObj = transform.Find("Icon");
                if (iconObj != null) icon = iconObj.GetComponent<Image>();
            }

            if (countText == null)
            {
                var textObj = transform.Find("Count");
                if (textObj != null) countText = textObj.GetComponent<TextMeshProUGUI>();
            }
        }

        /// <summary>
        /// Isi slot dengan sprite icon dan jumlah item.
        /// Angka cuma ditampilin kalau amount > 1 (gaya umum inventory game).
        /// </summary>
        public void SetItem(ResourceType type, Sprite sprite, int amount)
        {
            ItemType = type;
            ItemAmount = amount;
            HasItem = true;

            if (icon != null)
            {
                icon.sprite = sprite;
                icon.enabled = sprite != null;
            }

            if (countText != null)
            {
                bool showCount = amount > 1;
                countText.text = showCount ? amount.ToString() : string.Empty;
                countText.enabled = showCount;
            }
        }

        /// <summary>
        /// Kosongkan slot (dipanggil untuk slot yang belum ada isinya).
        /// </summary>
        public void Clear()
        {
            HasItem = false;

            if (icon != null)
            {
                icon.sprite = null;
                icon.enabled = false;
            }

            if (countText != null)
            {
                countText.text = string.Empty;
                countText.enabled = false;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!HasItem) return;
            OnSlotHoverEnter?.Invoke(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!HasItem) return;
            OnSlotHoverExit?.Invoke(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!HasItem) return;
            OnSlotClicked?.Invoke(this);
        }
    }
}
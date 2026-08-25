// ============================================================
// FILE: InventoryUI.cs
// ATTACH TO: GameObject "InventoryUI" (bisa di bawah Canvas, atau
//            GameObject manager terpisah - yang penting persistent
//            selama scene aktif, karena dia yang dengerin tombol I)
// ============================================================
//
// Tanggung jawab:
// 1. Toggle buka/tutup panel inventory pas tombol I ditekan
// 2. Pas dibuka, render ulang semua slot berdasarkan data di PlayerInventory
// 3. Auto-refresh kalau inventory berubah SELAGI panel lagi kebuka
//    (misal player mungutin kayu sambil panel inventory terbuka)
//
// SETUP DI EDITOR:
// 1. Bikin Canvas > Panel (nama bebas, misal "InventoryPanel") - ini yang
//    di-assign ke field "Panel Root". Panel ini yang bakal di-SetActive
//    true/false saat toggle.
// 2. Di dalam Panel, bikin child kosong dengan GridLayoutGroup:
//    - Grid Layout Group: Cell Size sesuaikan (misal 80x80), Constraint:
//      "Fixed Column Count" = 6
//    - Buat 30 child InventorySlot (6 kolom x 5 baris) dari prefab yang
//      punya komponen InventorySlotUI (lihat InventorySlotUI.cs)
// 3. Drag ke-30 slot itu ke array "Slots" di komponen ini, urutan bebas
//    asal konsisten (biasanya kiri-atas ke kanan-bawah)
// 4. Bikin asset ResourceIconDatabase (lihat file itu) dan assign ke
//    field "Icon Database", isi icon tiap ResourceType
// 5. Pastikan panel dalam keadaan non-aktif di awal (script ini bakal
//    matiin otomatis di Awake juga, jadi aman kalau lupa)
//
// CATATAN SOAL SLOT KOSONG:
// Grid nampilin item yang jumlahnya > 0 dulu (urut sesuai deklarasi enum
// ResourceType), sisa slot yang belum kepakai otomatis dikosongin.
// Kalau jumlah jenis resource yang dimiliki player pernah lebih dari 30,
// item yang gak muat gak akan tampil - untuk scope sekarang ini cukup,
// tapi kabarin kalau lo butuh scrolling/pagination nanti.

using System.Collections.Generic;
using UnityEngine;
using Game.Stats;
using Game.Utility;

namespace Game.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private InventorySlotUI[] slots; // isi 30 slot sesuai grid 6x5
        [SerializeField] private ResourceIconDatabase iconDatabase;
        [SerializeField] private InventoryTooltipUI tooltip;
        [SerializeField] private KeyCode toggleKey = KeyCode.I;

        private bool isOpen;

        // Urutan tipe item per posisi slot, sekali ke-assign gak pernah
        // berubah lagi - biar posisi item stabil, gak lompat-lompat tiap
        // kali RefreshAll() jalan karena ada tipe baru masuk inventory.
        private readonly List<ResourceType> knownTypes = new List<ResourceType>();

        private void Awake()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            if (tooltip != null)
            {
                tooltip.Hide();
            }
        }

        private void OnEnable()
        {
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.OnItemChanged += HandleItemChanged;
            }

            SubscribeSlotEvents();
        }

        private void OnDisable()
        {
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.OnItemChanged -= HandleItemChanged;
            }

            UnsubscribeSlotEvents();
        }

        private void SubscribeSlotEvents()
        {
            if (slots == null) return;

            foreach (var slot in slots)
            {
                if (slot == null) continue;
                slot.OnSlotHoverEnter += HandleSlotHoverEnter;
                slot.OnSlotHoverExit += HandleSlotHoverExit;
            }
        }

        private void UnsubscribeSlotEvents()
        {
            if (slots == null) return;

            foreach (var slot in slots)
            {
                if (slot == null) continue;
                slot.OnSlotHoverEnter -= HandleSlotHoverEnter;
                slot.OnSlotHoverExit -= HandleSlotHoverExit;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                Toggle();
            }
        }

        public void Toggle()
        {
            isOpen = !isOpen;

            if (panelRoot != null)
            {
                panelRoot.SetActive(isOpen);
            }

            // Munculin & unlock cursor pas inventory kebuka, biar bisa
            // hover/klik slot. Balikin ke keadaan semula (biasanya locked
            // buat camera look) pas ketutup.
            Cursor.visible = isOpen;
            Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;

            if (!isOpen && tooltip != null)
            {
                tooltip.Hide();
            }

            if (isOpen)
            {
                RefreshAll();
            }
        }

        private void HandleItemChanged(ResourceType type, int newAmount)
        {
            // Cukup refresh kalau panel lagi kebuka, biar gak kerja sia-sia
            // pas panel ketutup.
            if (isOpen)
            {
                RefreshAll();
            }
        }

        private void HandleSlotHoverEnter(InventorySlotUI slot)
        {
            if (tooltip == null || iconDatabase == null) return;

            InteractableData data = iconDatabase.GetData(slot.ItemType);
            tooltip.Show(data, slot.ItemAmount, slot.transform.position);
        }

        private void HandleSlotHoverExit(InventorySlotUI slot)
        {
            if (tooltip == null) return;
            tooltip.Hide();
        }

        private void RefreshAll()
        {
            if (PlayerInventory.Instance == null || slots == null || slots.Length == 0)
            {
                return;
            }

            // Cuma NAMBAH tipe baru yang belum pernah kelihatan ke akhir
            // list - tipe yang udah ada posisinya gak pernah disentuh lagi
            // di sini, jadi urutannya stabil selama-lamanya.
            foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
            {
                if (PlayerInventory.Instance.GetAmount(type) > 0 && !knownTypes.Contains(type))
                {
                    knownTypes.Add(type);
                }
            }

            for (int i = 0; i < slots.Length; i++)
            {
                if (i < knownTypes.Count)
                {
                    ResourceType type = knownTypes[i];
                    int amount = PlayerInventory.Instance.GetAmount(type);

                    if (amount > 0)
                    {
                        Sprite icon = iconDatabase != null ? iconDatabase.GetIcon(type) : null;
                        slots[i].SetItem(type, icon, amount);
                    }
                    else
                    {
                        // Jumlahnya abis (misal dipakai semua) - slot dikosongin,
                        // TAPI posisinya tetap direservasi buat tipe ini, gak
                        // dipakai tipe lain, biar kalau dipickup lagi nanti
                        // balik ke slot yang sama.
                        slots[i].Clear();
                    }
                }
                else
                {
                    slots[i].Clear();
                }
            }
        }
    }
}
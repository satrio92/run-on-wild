// ============================================================
// FILE: InventoryTooltipUI.cs
// ATTACH TO: GameObject "Tooltip" - taruh di dalam Canvas yang sama
//            dengan InventoryPanel, TAPI SEJAJAR (bukan child dari
//            panel/grid), biar posisinya gak ke-affect GridLayoutGroup
//            atau Content Size Fitter apapun.
// ============================================================
//
// Kotak kecil yang nongol pas slot inventory di-hover, nampilin nama
// item, deskripsi, dan jumlah yang dimiliki player. Data nama/deskripsi
// diambil dari InteractableData (SO yang udah ada), disalurkan lewat
// ResourceIconDatabase -> InventoryUI -> ke sini.
//
// SETUP DI EDITOR:
// 1. Di Canvas yang sama, bikin GameObject baru "Tooltip" (sejajar
//    InventoryPanel, bukan child-nya)
// 2. Di dalamnya bikin:
//    - Panel/Image background (drag ke field "Panel")
//    - Text (TMP) "NameText"
//    - Text (TMP) "DescriptionText"
//    - Text (TMP) "AmountText"
// 3. Assign keempatnya ke field yang sesuai di komponen ini
// 4. Biarin GameObject "Tooltip" ini aktif di Hierarchy (script yang
//    bakal matiin otomatis lewat Hide() di Awake)
// 5. Drag GameObject ini ke field "Tooltip" di komponen InventoryUI

using UnityEngine;
using TMPro;
using Game.Utility;

namespace Game.UI
{
    public class InventoryTooltipUI : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private RectTransform panel;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private TextMeshProUGUI amountText;

        [Header("Positioning")]
        [Tooltip("Offset dari posisi slot yang di-hover, biar tooltip gak nutupin slot-nya sendiri.")]
        [SerializeField] private Vector2 offset = new Vector2(16f, -16f);

        private void Awake()
        {
            Hide();
        }

        /// <summary>
        /// Munculin tooltip di dekat posisi slot yang di-hover.
        /// </summary>
        public void Show(InteractableData data, int amount, Vector3 anchorWorldPosition)
        {
            gameObject.SetActive(true);

            if (nameText != null)
            {
                nameText.text = data != null ? data.name : "Unknown Item";
            }

            if (descriptionText != null)
            {
                descriptionText.text = data != null ? data.description : string.Empty;
            }

            if (amountText != null)
            {
                amountText.text = $"x{amount}";
            }

            if (panel != null)
            {
                panel.position = anchorWorldPosition + (Vector3)offset;
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
// ============================================================
// FILE: CraftingRecipeRowUI.cs
// ATTACH TO: prefab "CraftingRow" - di-instantiate otomatis oleh
//            CraftingUI, satu row per CraftingRecipe di list.
// ============================================================
//
// Nampilin 1 resep: icon+nama hasil, daftar bahan (ijo kalau cukup,
// merah kalau kurang), dan tombol Craft yang auto-disable kalau ada
// bahan yang belum cukup.
//
// STRUKTUR GAMEOBJECT YANG DIHARAPKAN (prefab CraftingRow):
//   CraftingRow (root)
//   |- ResultIcon    (Image)
//   |- ResultName    (TextMeshProUGUI)
//   |- Ingredients   (TextMeshProUGUI, multi-line, rich text ON)
//   |- CraftButton   (Button, dengan child Text/TMP buat label "Craft")

using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Game.Stats;
using Game.Utility;

namespace Game.UI
{
    public class CraftingRecipeRowUI : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Image resultIcon;
        [SerializeField] private TextMeshProUGUI resultNameText;
        [SerializeField] private TextMeshProUGUI ingredientsText;
        [SerializeField] private Button craftButton;

        [Header("Warna status bahan")]
        [SerializeField] private Color enoughColor = new Color(0.545f, 0.765f, 0.290f); // #8BC34A
        [SerializeField] private Color missingColor = new Color(0.898f, 0.451f, 0.451f); // #E57373
        [SerializeField] private string enoughColorHex = "#8BC34A";
        [SerializeField] private string missingColorHex = "#E57373";

        private CraftingRecipe recipe;
        private ResourceIconDatabase iconDatabase;

        public event Action<CraftingRecipe> OnCraftClicked;

        public void Setup(CraftingRecipe recipe, ResourceIconDatabase iconDatabase)
        {
            this.recipe = recipe;
            this.iconDatabase = iconDatabase;

            if (resultIcon != null)
            {
                Sprite sprite = iconDatabase != null ? iconDatabase.GetIcon(recipe.resultType) : null;
                resultIcon.sprite = sprite;
                resultIcon.enabled = sprite != null;
            }

            if (resultNameText != null)
            {
                string name = iconDatabase != null ? iconDatabase.GetDisplayName(recipe.resultType) : recipe.resultType.ToString();
                resultNameText.text = recipe.resultAmount > 1 ? $"{name} x{recipe.resultAmount}" : name;
            }

            if (craftButton != null)
            {
                craftButton.onClick.RemoveAllListeners();
                craftButton.onClick.AddListener(() => OnCraftClicked?.Invoke(recipe));
            }

            Refresh();
        }

        /// <summary>
        /// Update tampilan jumlah bahan (dibanding stok PlayerInventory
        /// sekarang) dan status tombol Craft. Dipanggil CraftingUI tiap
        /// kali panel dibuka atau ada perubahan di inventory.
        /// </summary>
        public void Refresh()
        {
            if (recipe == null) return;

            bool canCraft = true;
            var sb = new StringBuilder();

            foreach (var ingredient in recipe.ingredients)
            {
                int owned = PlayerInventory.Instance != null ? PlayerInventory.Instance.GetAmount(ingredient.type) : 0;
                bool enough = owned >= ingredient.amount;
                if (!enough) canCraft = false;

                string name = iconDatabase != null ? iconDatabase.GetDisplayName(ingredient.type) : ingredient.type.ToString();
                string color = enough ? enoughColorHex : missingColorHex;
                sb.AppendLine($"<color={color}>{name} {owned}/{ingredient.amount}</color>");
            }

            if (ingredientsText != null)
            {
                ingredientsText.text = sb.ToString();
            }

            if (craftButton != null)
            {
                craftButton.interactable = canCraft;
            }
        }
    }
}
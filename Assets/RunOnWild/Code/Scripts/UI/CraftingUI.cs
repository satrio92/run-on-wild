// ============================================================
// FILE: CraftingUI.cs
// ATTACH TO: GameObject "CraftingUI" (bisa di bawah Canvas yang sama
//            dengan InventoryUI, atau GameObject manager terpisah)
// ============================================================
//
// Panel TERPISAH dari InventoryUI (toggle sendiri, tombol C secara
// default). Beda dari grid inventory yang slot-nya fixed 30, di sini
// row DI-INSTANTIATE otomatis dari list "Recipes" - jadi nambah resep
// baru cukup drag CraftingRecipe asset baru ke array ini, gak perlu
// bikin/drag row manual satu-satu di Editor.
//
// SETUP DI EDITOR:
// 1. Bikin Canvas > Panel baru "CraftingPanel" (sejajar InventoryPanel)
// 2. Di dalamnya bikin child kosong "RecipeList" dengan Vertical Layout
//    Group + Content Size Fitter (Vertical Fit: Preferred Size) -
//    kalau daftar resep bisa panjang, bungkus RecipeList ini di dalam
//    ScrollRect biar bisa di-scroll
// 3. Bikin prefab "CraftingRow" (lihat CraftingRecipeRowUI.cs buat
//    struktur GameObject-nya), pasang komponen CraftingRecipeRowUI
// 4. Pasang script ini di GameObject "CraftingUI", assign:
//    - Panel Root -> CraftingPanel
//    - Recipe List Container -> transform "RecipeList"
//    - Row Prefab -> prefab CraftingRow
//    - Recipes -> drag semua CraftingRecipe asset yang mau ditampilkan
//    - Icon Database -> ResourceIconDatabase yang sama kayak InventoryUI
//
// CATATAN CURSOR: sama kayak InventoryUI, panel ini unlock+munculin
// cursor pas kebuka. Kalau InventoryUI dan CraftingUI bisa kebuka
// BARENGAN (misal tombol beda, gak saling nutup), dan salah satu
// ditutup duluan, cursor bisa ke-lock lagi walau panel satunya masih
// kebuka - ini edge case yang belum dihandle, kabarin kalau kejadian
// beneran biar disatuin logic cursor-nya ke 1 tempat.

using System.Collections.Generic;
using UnityEngine;
using Game.Stats;
using Game.Utility;

namespace Game.UI
{
    public class CraftingUI : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Transform recipeListContainer;
        [SerializeField] private CraftingRecipeRowUI rowPrefab;
        [SerializeField] private CraftingRecipe[] recipes;
        [SerializeField] private ResourceIconDatabase iconDatabase;
        [SerializeField] private KeyCode toggleKey = KeyCode.C;

        private readonly List<CraftingRecipeRowUI> spawnedRows = new List<CraftingRecipeRowUI>();
        private bool isOpen;
        private bool rowsSpawned;

        private void Awake()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.OnItemChanged += HandleItemChanged;
            }
        }

        private void OnDisable()
        {
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.OnItemChanged -= HandleItemChanged;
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

            if (!rowsSpawned)
            {
                SpawnRows();
            }

            if (panelRoot != null)
            {
                panelRoot.SetActive(isOpen);
            }

            Cursor.visible = isOpen;
            Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;

            if (isOpen)
            {
                RefreshAll();
            }
        }

        private void SpawnRows()
        {
            rowsSpawned = true;

            if (rowPrefab == null || recipeListContainer == null || recipes == null) return;

            foreach (var recipe in recipes)
            {
                if (recipe == null) continue;

                CraftingRecipeRowUI row = Instantiate(rowPrefab, recipeListContainer);
                row.Setup(recipe, iconDatabase);
                row.OnCraftClicked += HandleCraftClicked;
                spawnedRows.Add(row);
            }
        }

        private void HandleItemChanged(ResourceType type, int newAmount)
        {
            if (isOpen)
            {
                RefreshAll();
            }
        }

        private void HandleCraftClicked(CraftingRecipe recipe)
        {
            if (PlayerInventory.Instance == null) return;

            bool success = PlayerInventory.Instance.TryCraft(recipe);
            if (!success)
            {
                Debug.Log($"[CraftingUI] Gagal craft {recipe.resultType} - bahan belum cukup.");
            }

            // TryCraft yang berhasil udah trigger OnItemChanged (via AddItem/
            // TryConsume di PlayerInventory), yang bakal manggil RefreshAll()
            // lewat HandleItemChanged di atas. Panggil manual juga di sini
            // buat jaga-jaga kalau resep gagal (gak ada OnItemChanged yang
            // triggered, tapi gak masalah kalau di-refresh dobel).
            RefreshAll();
        }

        private void RefreshAll()
        {
            foreach (var row in spawnedRows)
            {
                if (row != null) row.Refresh();
            }
        }
    }
}
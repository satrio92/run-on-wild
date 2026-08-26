// ============================================================
// FILE: CraftingRecipe.cs
// CARA PAKAI: klik kanan di Project window ->
//   Create > Items > Crafting Recipe
//   Isi "Result Type" + "Result Amount" (barang yang dihasilkan),
//   lalu isi list "Ingredients" (bahan yang dibutuhkan).
// ============================================================
//
// 1 asset = 1 resep. Data-driven biar nambah resep baru gak perlu
// sentuh kode sama sekali - tinggal bikin asset baru, isi ingredient-nya.

using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CraftingRecipe", menuName = "Items/Crafting Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Serializable]
    public struct Ingredient
    {
        public ResourceType type;
        public int amount;
    }

    [Header("Hasil crafting")]
    public ResourceType resultType;
    public int resultAmount = 1;

    [Header("Bahan yang dibutuhkan")]
    public List<Ingredient> ingredients = new List<Ingredient>();
}
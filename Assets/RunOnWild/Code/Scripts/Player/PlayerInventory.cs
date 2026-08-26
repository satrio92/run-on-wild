// ============================================================
// FILE: PlayerInventory.cs
// ATTACH TO: Player GameObject (atau GameObject manager terpisah, bebas)
// ============================================================
//
// Nyimpen item non-consumable yang dikumpulkan player (kayu, batu, dll) -
// beda dari Food/Water yang langsung dikonsumsi ke PlayerStats saat dipetik.
// Item di sini disimpan dulu, dipakai belakangan buat requirement
// Campfire (fire-making) dan ShelterBuildSpot.
//
// Pakai Dictionary<ResourceType, int> biar simpel - cukup buat nyimpen
// "punya berapa banyak tiap jenis resource", belum perlu slot-based
// inventory system yang lebih kompleks untuk scope skripsi ini.
//
// UPDATE (crafting): tambah TryCraft() - manfaatin HasEnough/TryConsume/
// AddItem yang udah ada, jadi gak ada logic baru yang beneran baru, cuma
// orkestrasi 3 method lama buat 1 resep CraftingRecipe.

using System;
using System.Collections.Generic;
using UnityEngine;
using Game.Utility;

namespace Game.Stats
{
    public class PlayerInventory : Singleton<PlayerInventory>
    {
        private Dictionary<ResourceType, int> items = new Dictionary<ResourceType, int>();

        // Event buat UI inventory nanti, kalau mau ditampilkan.
        // current, dipanggil tiap kali jumlah suatu resource berubah.
        public event Action<ResourceType, int> OnItemChanged;

        /// <summary>
        /// Tambah item ke inventory. Dipanggil dari ResourceNode.Interact()
        /// untuk resource tipe Wood (dan tipe non-consumable lain nanti).
        /// </summary>
        public void AddItem(ResourceType type, int amount)
        {
            if (amount <= 0) return;

            if (!items.ContainsKey(type))
            {
                items[type] = 0;
            }

            items[type] += amount;
            OnItemChanged?.Invoke(type, items[type]);

            Debug.Log($"[PlayerInventory] +{amount} {type} (total: {items[type]})");
        }

        /// <summary>
        /// Cek berapa banyak suatu resource yang dimiliki player sekarang.
        /// </summary>
        public int GetAmount(ResourceType type)
        {
            return items.ContainsKey(type) ? items[type] : 0;
        }

        /// <summary>
        /// Cek apakah player punya cukup jumlah suatu resource.
        /// Dipakai Campfire/ShelterBuildSpot sebelum ngizinin build.
        /// </summary>
        public bool HasEnough(ResourceType type, int requiredAmount)
        {
            return GetAmount(type) >= requiredAmount;
        }

        /// <summary>
        /// Kurangi/pakai sejumlah resource. Return true kalau berhasil
        /// (cukup jumlahnya), false kalau tidak cukup (tidak mengurangi apapun).
        /// Dipakai Campfire/ShelterBuildSpot saat requirement terpenuhi dan
        /// bangunan/api jadi dibuat.
        /// </summary>
        public bool TryConsume(ResourceType type, int requiredAmount)
        {
            if (!HasEnough(type, requiredAmount))
            {
                return false;
            }

            items[type] -= requiredAmount;
            OnItemChanged?.Invoke(type, items[type]);
            return true;
        }

        /// <summary>
        /// Coba craft 1 resep. Cek SEMUA ingredient cukup dulu sebelum
        /// motong apapun (jadi kalau ingredient ke-3 kurang, ingredient
        /// 1-2 gak ke-consume sia-sia). Return true kalau berhasil.
        /// </summary>
        public bool TryCraft(CraftingRecipe recipe)
        {
            if (recipe == null) return false;

            foreach (var ingredient in recipe.ingredients)
            {
                if (!HasEnough(ingredient.type, ingredient.amount))
                {
                    return false;
                }
            }

            foreach (var ingredient in recipe.ingredients)
            {
                TryConsume(ingredient.type, ingredient.amount);
            }

            AddItem(recipe.resultType, recipe.resultAmount);

            Debug.Log($"[PlayerInventory] Craft berhasil: +{recipe.resultAmount} {recipe.resultType}");
            return true;
        }
    }
}
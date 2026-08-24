// ============================================================
// FILE: ResourceIconDatabase.cs
// CARA PAKAI: klik kanan di Project window ->
//   Create > Game > Resource Icon Database
//   lalu isi list "entries" dengan icon tiap ResourceType di Inspector,
//   lalu assign asset ini ke field "Icon Database" di InventoryUI.
// ============================================================
//
// Kenapa dibikin ScriptableObject terpisah (bukan hardcode di script):
// - Desainer/lo sendiri bisa atur icon lewat Inspector, gak perlu ubah kode
// - Bisa dipakai ulang nanti di UI crafting (nampilin icon requirement)

using System;
using System.Collections.Generic;
using UnityEngine;
using Game.Utility;

namespace Game.UI
{
    [CreateAssetMenu(fileName = "ResourceIconDatabase", menuName = "Game/Resource Icon Database")]
    public class ResourceIconDatabase : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public ResourceType type;
            public Sprite icon;
            public string displayName; // opsional, fallback kalau data di bawah kosong
            public InteractableData data; // sumber nama/deskripsi buat tooltip
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();

        private Dictionary<ResourceType, Entry> lookup;

        private void BuildLookupIfNeeded()
        {
            if (lookup != null) return;

            lookup = new Dictionary<ResourceType, Entry>();
            foreach (var entry in entries)
            {
                lookup[entry.type] = entry;
            }
        }

        public Sprite GetIcon(ResourceType type)
        {
            BuildLookupIfNeeded();
            return lookup.TryGetValue(type, out var entry) ? entry.icon : null;
        }

        /// <summary>
        /// Ambil InteractableData (nama, deskripsi) buat resource type tertentu.
        /// Dipakai InventoryTooltipUI pas slot di-hover.
        /// </summary>
        public InteractableData GetData(ResourceType type)
        {
            BuildLookupIfNeeded();
            return lookup.TryGetValue(type, out var entry) ? entry.data : null;
        }

        public string GetDisplayName(ResourceType type)
        {
            BuildLookupIfNeeded();
            if (lookup.TryGetValue(type, out var entry) && !string.IsNullOrEmpty(entry.displayName))
            {
                return entry.displayName;
            }
            return type.ToString();
        }
    }
}
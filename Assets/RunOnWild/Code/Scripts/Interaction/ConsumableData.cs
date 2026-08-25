// ============================================================
// FILE: ConsumableData.cs
// CARA PAKAI: klik kanan di Project window ->
//   Create > Items > Consumable
//   Isi field name/description/interactPrompt (dari InteractableData),
//   plus 4 field efek di bawah - biarin 0 kalau item itu gak ngefek ke
//   stat tersebut (misal Pills cuma isi healthAmount, sisanya 0).
// ============================================================
//
// Subclass dari InteractableData yang udah ada, khusus buat item yang
// bisa "dipakai/dimakan" dan punya efek ke PlayerStats (Apple, RawMeat,
// Pills, MedicineKit, dst). Sengaja dibikin extend, bukan field baru di
// InteractableData langsung, biar item non-consumable (kayu, batu) tetap
// pakai InteractableData polos tanpa field yang gak relevan buat mereka.
//
// Field-nya sengaja float polos (bukan ada toggle isEnabled terpisah),
// 0 = gak ngefek ke stat itu. Ini yang bakal dibaca nanti pas player
// pilih "makan/pakai" item dari UI inventory (fitur berikutnya).

using UnityEngine;

[CreateAssetMenu(fileName = "ConsumableData", menuName = "Items/Consumable")]
public class ConsumableData : InteractableData
{
    [Header("Efek saat dikonsumsi (0 = tidak berpengaruh ke stat itu)")]
    [Tooltip("Contoh: MedicineKit healthAmount besar, Apple healthAmount kecil.")]
    public float healthAmount = 0f;

    [Tooltip("Stamina TIDAK terhubung ke Hunger/Thirst - stat independen sendiri. " +
             "Contoh: Pills bisa dikasih staminaAmount buat efek 'energy boost'.")]
    public float staminaAmount = 0f;

    [Tooltip("Contoh: Apple/RawMeat isi ini, MedicineKit biasanya 0.")]
    public float hungerAmount = 0f;

    [Tooltip("Biasanya 0 kecuali mau bikin item semacam 'energy drink'.")]
    public float thirstAmount = 0f;
}
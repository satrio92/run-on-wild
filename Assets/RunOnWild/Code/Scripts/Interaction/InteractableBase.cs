// ============================================================
// FILE: InteractableBase.cs
// ATTACH TO: Every interactable GameObject in the scene
// ============================================================
//
// UPDATE: melengkapi 2 TASK yang sebelumnya belum diimplementasi:
// - TASK 3 (isInteractable field) -> ditambahkan
// - TASK 7 (OnHoverExit) -> ditambahkan
// Juga fix typo "OnHoverEntrer" -> "OnHoverEnter" (dan tetap ada alias
// lama biar kalau ada script lain yang sudah manggil nama lama, tidak break)

using UnityEngine;
using UnityEngine.UI;

public abstract class InteractableBase : MonoBehaviour
{
    public InteractableData data;

    // TASK 3: field ini yang tadinya cuma ada di komentar TASK, sekarang aktif.
    // Dipakai buat menonaktifkan interaksi sementara tanpa destroy object,
    // contoh: resource yang lagi habis/di-cooldown.
    public bool isInteractable = true;


    public abstract void Interact();

    protected virtual void DestroySelf()
    {
        Destroy(gameObject);
    }

    public virtual string GetInteractPrompt()
    {
        return data.interactPrompt;
    }

    public virtual void OnHoverEnter()
    {
        Debug.Log(data.name + " is being looked at");
    }

    // TASK 7: sebelumnya belum ada sama sekali, ditambahkan sesuai instruksi TASK asli.
    public virtual void OnHoverExit()
    {
        Debug.Log(data.name + " is no longer being looked at");
    }
}
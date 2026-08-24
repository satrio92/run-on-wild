// ============================================================
// FILE: PlayerInteraction.cs
// ATTACH TO: Player GameObject (the one with the Camera as child)
// ============================================================
//
// FIX: GetComponent<Outline>() dikasih null-check - sebelumnya crash
// (NullReferenceException) tiap kali raycast kena interactable yang
// belum ditempelin component Outline, dan crash itu nge-stop seluruh
// method sebelum sempat manggil uiManager.ShowTooltip() - makanya
// tooltip sama sekali nggak muncul.
//
// FIX: mekanisme HOLD E dikembaliin (sempat ke-drop pas nambahin fitur
// outline & ChoppableTree kemarin) - interact sekarang butuh nahan E
// selama holdDuration lagi, bukan sekali pencet.

using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast Settings")]
    public float interactRange = 3.0f;
    public LayerMask interactableLayer;
    private Transform rayOrigin;
    private InteractableBase currentTarget;

    [Header("Hold Settings")]
    [SerializeField] private float holdDuration = 1.5f;
    private float holdTimer = 0f;

    [Header("Reference")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private UIManager uiManager;
    [Tooltip("Panel box progress khusus buat chop pohon - opsional, boleh dikosongkan kalau belum dipakai.")]
    [SerializeField] private ChopProgressUI chopProgressUI;

    void Start()
    {
        rayOrigin = playerCamera.transform.parent;
    }

    void Update()
    {
        HandleRaycast();
        HandleInput();
    }

    private void HandleRaycast()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactRange, interactableLayer))
        {
            Debug.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * interactRange, Color.green);
            InteractableBase interactable = hit.collider.GetComponentInParent<InteractableBase>();
            if (interactable != null)
            {
                if (interactable != currentTarget)
                {
                    if (currentTarget != null)
                    {
                        SetOutline(currentTarget, false);
                        currentTarget.OnHoverExit();
                    }

                    SetOutline(interactable, true);
                    interactable.OnHoverEnter();
                    currentTarget = interactable;
                    holdTimer = 0f; // reset timer kalau ganti target

                    // Kalau target-nya ChoppableTree, pakai box progress UI khusus,
                    // bukan tooltip teks biasa.
                    ChoppableTree tree = currentTarget as ChoppableTree;
                    if (chopProgressUI != null)
                    {
                        chopProgressUI.SetTarget(tree, tree != null ? tree.ChopsRequired : 0);
                    }
                }

                // Kalau lagi natap pohon, tooltip teks disembunyikan (box UI yang tampil).
                // Selain pohon, tooltip teks tetap jalan seperti biasa, di-refresh
                // tiap frame biar prompt dinamis (progress, dll) selalu up-to-date.
                if (currentTarget is ChoppableTree)
                {
                    uiManager.HideTooltip();
                }
                else
                {
                    uiManager.ShowTooltip(currentTarget.GetInteractPrompt());
                }
            }
        }
        else
        {
            Debug.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * interactRange, Color.red);
            if (currentTarget != null)
            {
                SetOutline(currentTarget, false);
                currentTarget.OnHoverExit();
                uiManager.HideTooltip();
                if (chopProgressUI != null)
                {
                    chopProgressUI.SetTarget(null, 0);
                }
                currentTarget = null;
                holdTimer = 0f;
            }
        }
    }

    private void HandleInput()
    {
        if (currentTarget == null || !currentTarget.isInteractable)
        {
            holdTimer = 0f;
            return;
        }

        if (Input.GetKey(KeyCode.E))
        {
            holdTimer += Time.deltaTime;

            // opsional: update progress bar generik di sini
            // uiManager.UpdateHoldProgress(holdTimer / holdDuration);

            if (holdTimer >= holdDuration)
            {
                currentTarget.Interact(); // <- SetActive & DestroySelf terjadi DI DALAM sini (di Weapon.cs)
                holdTimer = 0f;

                // cek fake-null, karena currentTarget mungkin baru saja di-destroy
                if (currentTarget == null)
                {
                    uiManager.HideTooltip();
                }
                else if (currentTarget.isInteractable)
                {
                    if (!(currentTarget is ChoppableTree))
                    {
                        uiManager.ShowTooltip(currentTarget.GetInteractPrompt());
                    }
                }
                else
                {
                    uiManager.HideTooltip();
                }
            }
        }
        else
        {
            holdTimer = 0f; // reset kalau E dilepas sebelum selesai hold
        }
    }

    /// <summary>
    /// Null-safe wrapper buat nyalain/matiin Outline - interactable yang belum
    /// ditempelin component Outline nggak bakal bikin crash, cuma nggak
    /// keliatan outline-nya doang.
    /// </summary>
    private void SetOutline(InteractableBase target, bool enabled)
    {
        Outline outline = target.GetComponent<Outline>();
        if (outline != null)
        {
            outline.enabled = enabled;
        }
    }
}
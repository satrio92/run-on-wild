// ============================================================
// FILE: PlayerInteraction.cs
// ATTACH TO: Player GameObject (the one with the Camera as child)
// ============================================================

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
                    //Debug.Log("Target baru: " + interactable.name);
                    if (currentTarget != null)
                    {
                        currentTarget.OnHoverExit();
                    }

                    interactable.OnHoverEnter();
                    uiManager.ShowTooltip(interactable.GetInteractPrompt());
                    currentTarget = interactable;
                    holdTimer = 0f; // reset timer kalau ganti target
                }
            }
        }
        else
        {
            Debug.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * interactRange, Color.red);
            if (currentTarget != null)
            {
                currentTarget.OnHoverExit();
                uiManager.HideTooltip();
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
            Debug.Log("E dipendet");

            // opsional: update progress bar di sini
            // uiManager.UpdateHoldProgress(holdTimer / holdDuration);

            if (holdTimer >= holdDuration)
            {
                Debug.Log("Hold selesai, panggil Interact()");
                currentTarget.Interact(); // <- SetActive & DestroySelf terjadi DI DALAM sini (di Weapon.cs)
                holdTimer = 0f;

                // cek fake-null, karena currentTarget mungkin baru saja di-destroy
                if (currentTarget == null)
                {
                    uiManager.HideTooltip();
                }
                else if (currentTarget.isInteractable)
                {
                    uiManager.ShowTooltip(currentTarget.GetInteractPrompt());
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
}
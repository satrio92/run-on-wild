// ============================================================
// FILE: HuntingAxeHeld.cs
// ATTACH TO: AxeOnPlayer (object di tangan)
// ============================================================

using UnityEngine;

public class HuntingAxeHeld : WeaponBase
{
    [Header("Axe Specific")]
    [Tooltip("Jarak maksimum axe bisa kena target di depan (buat chop tree).")]
    [SerializeField] private float attackRange = 3f;

    public override void Use()
    {
        PlaySwingAnimation();

        Camera cam = Camera.main;
        if (cam == null) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, attackRange))
        {
            ChoppableTree tree = hit.collider.GetComponentInParent<ChoppableTree>();
            if (tree != null)
            {
                tree.Chop();
            }
        }
    }
}
// ============================================================
// FILE: ChopProgressUI.cs
// ATTACH TO: Panel UI berisi beberapa kotak (Image) di Canvas
// ============================================================
//
// Nampilin progress chop sebagai kotak-kotak yang nyala satu-satu
// (misal 4 kotak, kotak ke-1 nyala pas chop pertama, dst), sebagai
// pengganti tooltip teks "1/3, 2/3, 3/3" yang sebelumnya dipakai.
//
// Cara kerja: subscribe ke event OnChopProgressChanged dari
// ChoppableTree yang lagi di-chop (di-assign dari PlayerInteraction
// atau langsung dari HuntingAxeHeld saat mulai chop pohon tertentu).

using UnityEngine;
using UnityEngine.UI;

public class ChopProgressUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("GameObject panel yang di-show/hide (biasanya object ini sendiri).")]
    [SerializeField] private GameObject panelRoot;
    [Tooltip("Kotak-kotak progress, urutkan dari kiri ke kanan sesuai urutan chop.")]
    [SerializeField] private Image[] progressBoxes;

    [Header("Colors")]
    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.3f);
    [SerializeField] private Color filledColor = new Color(0.72f, 0.53f, 0.29f);

    private ChoppableTree currentTree;

    private void Awake()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    /// <summary>
    /// Dipanggil dari luar (PlayerInteraction/HuntingAxeHeld) saat player mulai
    /// natap/nge-target pohon tertentu. Kalau tree null, panel disembunyikan.
    /// </summary>
    public void SetTarget(ChoppableTree tree, int chopsRequired)
    {
        if (currentTree == tree) return;

        if (currentTree != null)
        {
            currentTree.OnChopProgressChanged -= HandleProgressChanged;
            currentTree.OnTreeFelled -= HandleTreeFelled;
        }

        currentTree = tree;

        if (currentTree == null)
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            return;
        }

        currentTree.OnChopProgressChanged += HandleProgressChanged;
        currentTree.OnTreeFelled += HandleTreeFelled;

        if (panelRoot != null) panelRoot.SetActive(true);
        SetProgress(0, chopsRequired);
    }

    private void HandleProgressChanged(int current, int max)
    {
        SetProgress(current, max);
    }

    private void HandleTreeFelled()
    {
        SetTarget(null, 0);
    }

    private void SetProgress(int current, int max)
    {
        for (int i = 0; i < progressBoxes.Length; i++)
        {
            bool shouldBeVisible = i < max;
            progressBoxes[i].gameObject.SetActive(shouldBeVisible);

            if (shouldBeVisible)
            {
                progressBoxes[i].color = i < current ? filledColor : emptyColor;
            }
        }
    }
}
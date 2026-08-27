// ============================================================
// FILE: CraftingEntryUI.cs
// ATTACH TO: prefab entry khusus Crafting Info
// ============================================================

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingEntryUI : MonoBehaviour
{
    [SerializeField] private Image resultIcon;
    [SerializeField] private TMP_Text resultNameText;

    [Header("Prefab kecil buat 1 icon resource (icon + text jumlah)")]
    [SerializeField] private GameObject requiredResourceSlotPrefab;
    [SerializeField] private Transform requiredResourceContainer; // parent ber-HorizontalLayoutGroup

    public void SetData(CraftingInfoData data)
    {
        resultIcon.sprite = data.resultIcon;
        resultNameText.text = data.resultName;

        // Bersihin slot lama (jaga-jaga kalau entry ini di-reuse/pooling)
        foreach (Transform child in requiredResourceContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (RequiredResource req in data.requiredResources)
        {
            GameObject slot = Instantiate(requiredResourceSlotPrefab, requiredResourceContainer);
            Image slotIcon = slot.transform.Find("Icon").GetComponent<Image>();
            TMP_Text slotAmount = slot.transform.Find("AmountText").GetComponent<TMP_Text>();

            slotIcon.sprite = req.icon;
            slotAmount.text = $"x{req.amount}";
        }
    }
}
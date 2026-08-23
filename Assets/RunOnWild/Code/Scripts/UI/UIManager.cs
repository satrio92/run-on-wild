using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject itemTooltip;
    [SerializeField] private TextMeshProUGUI TooltipText;

    private RectTransform tooltipRect;

    private void Awake()
    {
        itemTooltip.SetActive(false);
        tooltipRect = itemTooltip.GetComponent<RectTransform>();
    }

    public void ShowTooltip(string interactPrompt)
    {
        TooltipText.text = interactPrompt;
        itemTooltip.SetActive(true);

        // Force Unity langsung recalculate layout saat itu juga,
        // jangan nunggu frame berikutnya. Ini fix untuk kasus object
        // di dalam Layout Group yang "aktif tapi invisible" karena
        // ukuran/posisinya belum ke-rebuild.
        if (tooltipRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(tooltipRect);
        }
    }

    public void HideTooltip()
    {
        itemTooltip.SetActive(false);
    }

    public void UpdateTooltip()
    {

    }

    public void ShowReadable()
    {

    }

    private void CloseReadable()
    {

    }
}
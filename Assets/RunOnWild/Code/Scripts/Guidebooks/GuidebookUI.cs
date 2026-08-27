// ============================================================
// FILE: GuidebookUI.cs
// ATTACH TO: object "GuidebookPanel" (root panel guidebook)
// ============================================================

using System.Collections.Generic;
using UnityEngine;

public class GuidebookUI : MonoBehaviour
{
    [Header("Tab Buttons & Pages")]
    [SerializeField] private GameObject weaponPage;
    [SerializeField] private GameObject resourcePage;
    [SerializeField] private GameObject craftingPage;

    [Header("Tab Button Visual (opsional - highlight tab aktif)")]
    [SerializeField] private GameObject weaponTabHighlight;
    [SerializeField] private GameObject resourceTabHighlight;
    [SerializeField] private GameObject craftingTabHighlight;

    [Header("Content Container per Page")]
    [SerializeField] private Transform weaponContent;
    [SerializeField] private Transform resourceContent;
    [SerializeField] private Transform craftingContent;

    [Header("Prefabs")]
    [SerializeField] private GameObject weaponEntryPrefab;
    [SerializeField] private GameObject resourceEntryPrefab;
    [SerializeField] private GameObject craftingEntryPrefab;

    [Header("Data")]
    [SerializeField] private List<WeaponInfoData> weaponData;
    [SerializeField] private List<ResourceInfoData> resourceData;
    [SerializeField] private List<CraftingInfoData> craftingData;

    [Header("Panel Root (yang di-enable/disable pas toggle)")]
    [Tooltip("Drag object ini sendiri (GuidebookPanel), atau child panel visualnya kalau beda dari root.")]
    [SerializeField] private GameObject guidebookPanelRoot;

    private bool isOpen = false;

    private void Start()
    {
        PopulateWeaponPage();
        PopulateResourcePage();
        PopulateCraftingPage();
        ShowTab(0);

        if (guidebookPanelRoot != null) guidebookPanelRoot.SetActive(false); // disable di awal
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (isOpen) CloseGuidebook();
            else OpenGuidebook();
        }
    }

    public void OpenGuidebook()
    {
        isOpen = true;
        if (guidebookPanelRoot != null) guidebookPanelRoot.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseGuidebook()
    {
        isOpen = false;
        if (guidebookPanelRoot != null) guidebookPanelRoot.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // ===================== TAB SWITCHING =====================

    public void ShowTab(int index)
    {
        weaponPage.SetActive(index == 0);
        resourcePage.SetActive(index == 1);
        craftingPage.SetActive(index == 2);

        if (weaponTabHighlight != null) weaponTabHighlight.SetActive(index == 0);
        if (resourceTabHighlight != null) resourceTabHighlight.SetActive(index == 1);
        if (craftingTabHighlight != null) craftingTabHighlight.SetActive(index == 2);
    }

    // ===================== POPULATE LIST =====================

    private void PopulateWeaponPage()
    {
        foreach (WeaponInfoData data in weaponData)
        {
            GameObject entry = Instantiate(weaponEntryPrefab, weaponContent);
            entry.GetComponent<GuidebookEntryUI>().SetWeapon(data);
        }
    }

    private void PopulateResourcePage()
    {
        foreach (ResourceInfoData data in resourceData)
        {
            GameObject entry = Instantiate(resourceEntryPrefab, resourceContent);
            entry.GetComponent<GuidebookEntryUI>().SetResource(data);
        }
    }

    private void PopulateCraftingPage()
    {
        foreach (CraftingInfoData data in craftingData)
        {
            GameObject entry = Instantiate(craftingEntryPrefab, craftingContent);
            entry.GetComponent<CraftingEntryUI>().SetData(data);
        }
    }
}
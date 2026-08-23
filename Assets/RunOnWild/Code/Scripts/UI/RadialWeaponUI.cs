// ============================================================
// FILE: RadialWeaponUI.cs
// ATTACH TO: Panel container (misal "RadialWeaponPanel") di Canvas
// ============================================================
//
// Radial wheel buat pilih weapon: buka panel, lalu klik salah satu slot
// buat langsung equip. Jumlah slot MENYESUAIKAN isi ownedWeapons
// (dinamis) - posisi tiap weapon di wheel cuma berubah kalau isi
// list-nya sendiri berubah (nambah/drop weapon), bukan geser random.
//
// RENCANA KE DEPAN: panel ini bakal digabung jadi satu sama panel
// Inventory umum (dibuka bareng tombol I, Inventory di kiri + wheel
// ini di kanan). Makanya toggle key di sini udah dipasang ke I dari
// awal, dan proses buka/tutup diekspos lewat method public
// (OpenPanel/ClosePanel/TogglePanel) - biar nanti gampang dipanggil
// dari UIManager pusat tanpa perlu 2 script yang sama-sama dengerin
// tombol I secara terpisah (kalau itu kejadian nanti, tinggal nonaktifin
// bagian toggle di Update() script ini dan biarin UIManager yang panggil).

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RadialWeaponUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("GameObject panel yang di-show/hide - biasanya object ini sendiri.")]
    [SerializeField] private GameObject panelRoot;
    [Tooltip("RectTransform pusat lingkaran, tempat slot-slot (icon+label) diposisikan mengelilinginya.")]
    [SerializeField] private RectTransform centerPoint;
    [Tooltip("Prefab 1 slot weapon (Button + Icon + Label), harus punya component WeaponSlotUI.")]
    [SerializeField] private WeaponSlotUI slotPrefab;
    [Tooltip("Parent Transform tempat wedge visual (background pie slice) di-spawn. Harus di BAWAH centerPoint di Hierarchy supaya kerender di belakang icon/label.")]
    [SerializeField] private RectTransform wedgeContainer;
    [Tooltip("Prefab wedge visual - 1 Image dengan Image Type: Filled, Fill Method: Radial 360.")]
    [SerializeField] private Image wedgePrefab;

    [Header("Layout Settings")]
    [SerializeField] private float radius = 150f;

    [Header("Wedge Colors")]
    [SerializeField] private Color wedgeNormalColor = new Color(0.5f, 0.5f, 0.5f);
    [SerializeField] private Color wedgeActiveColor = new Color(0.72f, 0.53f, 0.29f);

    [Header("Input")]
    [Tooltip("Tombol buka/tutup wheel. Default I, karena rencananya nanti ini dipanggil bareng panel Inventory.")]
    [SerializeField] private KeyCode toggleKey = KeyCode.I;

    private readonly List<WeaponSlotUI> spawnedSlots = new List<WeaponSlotUI>();
    private readonly List<Image> spawnedWedges = new List<Image>();
    private bool isOpen = false;

    // Dicek dari PlayerController (bagian mouse look) buat tau kapan harus
    // berhenti muter kamera - selama panel ini kebuka, mouse dipakai buat
    // klik slot, bukan buat nengok. Tambahkan 1 baris di method mouse-look:
    //   if (RadialWeaponUI.IsOpen) return;
    public static bool IsOpen { get; private set; }

    private void Awake()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (EquipmentManager.Instance != null)
        {
            EquipmentManager.Instance.OnWeaponListChanged += HandleWeaponListChanged;
            EquipmentManager.Instance.OnWeaponEquipped += HandleWeaponEquipped;
        }
    }

    private void OnDisable()
    {
        if (EquipmentManager.Instance != null)
        {
            EquipmentManager.Instance.OnWeaponListChanged -= HandleWeaponListChanged;
            EquipmentManager.Instance.OnWeaponEquipped -= HandleWeaponEquipped;
        }

        // Jaga-jaga panel kebuka pas object ini di-disable, jangan sampai
        // cursor/IsOpen nyangkut dalam kondisi salah.
        IsOpen = false;
    }

    private void Update()
    {
        // NOTE: kalau nanti ini digabung ke UIManager pusat yang juga dengerin
        // tombol I buat Inventory, pindahin logic toggle ini ke situ dan panggil
        // TogglePanel() dari sana - biar nggak dobel listener buat 1 tombol.
        if (Input.GetKeyDown(toggleKey))
        {
            TogglePanel();
        }
    }

    public void TogglePanel()
    {
        SetOpen(!isOpen);
    }

    public void OpenPanel()
    {
        SetOpen(true);
    }

    public void ClosePanel()
    {
        SetOpen(false);
    }

    private void SetOpen(bool open)
    {
        isOpen = open;
        IsOpen = open;

        if (panelRoot != null)
        {
            panelRoot.SetActive(open);
        }

        // Cursor perlu dilepas biar bisa klik slot, dikunci lagi biar FPS look normal.
        // NOTE: kalau nanti panel Inventory ikut buka bareng ini, sebaiknya cursor
        // handling dipindah ke 1 tempat pusat (UIManager) biar nggak rebutan sama
        // panel lain yang juga ngatur Cursor.lockState.
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;

        if (open)
        {
            RefreshSlots();
        }
    }

    private void HandleWeaponListChanged()
    {
        // Cuma perlu rebuild visual kalau wheel-nya emang lagi kebuka -
        // kalau ketutup, RefreshSlots() bakal jalan otomatis pas dibuka lagi.
        if (isOpen)
        {
            RefreshSlots();
        }
    }

    private void RefreshSlots()
    {
        foreach (var slot in spawnedSlots)
        {
            if (slot != null)
            {
                Destroy(slot.gameObject);
            }
        }
        spawnedSlots.Clear();

        foreach (var wedge in spawnedWedges)
        {
            if (wedge != null)
            {
                Destroy(wedge.gameObject);
            }
        }
        spawnedWedges.Clear();

        var owned = EquipmentManager.Instance.GetOwnedWeapons();
        int count = owned.Count;
        if (count == 0) return;

        for (int i = 0; i < count; i++)
        {
            float sliceAngle = 360f / count;
            float startAngle = sliceAngle * i;
            float centerAngle = startAngle + (sliceAngle / 2f);

            // --- Wedge visual (background pie slice) ---
            if (wedgePrefab != null && wedgeContainer != null)
            {
                Image wedge = Instantiate(wedgePrefab, wedgeContainer);
                wedge.fillAmount = 1f / count;
                wedge.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -startAngle);
                wedge.color = wedgeNormalColor;
                spawnedWedges.Add(wedge);
            }

            // --- Icon + label (clickable hotspot), diposisikan di tengah wedge-nya ---
            WeaponBase weapon = owned[i];
            string weaponLabel = weapon != null ? weapon.WeaponName : "Unarmed";
            Sprite weaponIcon = weapon != null ? weapon.Icon : null;

            WeaponSlotUI slot = Instantiate(slotPrefab, centerPoint);
            int capturedIndex = i;
            slot.Setup(capturedIndex, weaponLabel, weaponIcon, EquipmentManager.Instance.EquipByIndex);

            float rad = centerAngle * Mathf.Deg2Rad;
            Vector2 pos = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad)) * radius;
            slot.GetComponent<RectTransform>().anchoredPosition = pos;

            spawnedSlots.Add(slot);
        }

        HighlightCurrentSlot();
    }

    private void HandleWeaponEquipped(WeaponBase current)
    {
        HighlightCurrentSlot();

        // Auto-close panel setelah pilih weapon, biar terasa responsif.
        if (isOpen)
        {
            ClosePanel();
        }
    }

    private void HighlightCurrentSlot()
    {
        var owned = EquipmentManager.Instance.GetOwnedWeapons();
        WeaponBase current = EquipmentManager.Instance.GetCurrentWeapon();

        for (int i = 0; i < spawnedSlots.Count && i < owned.Count; i++)
        {
            bool isActive = owned[i] == current;
            spawnedSlots[i].SetHighlight(isActive);

            if (i < spawnedWedges.Count)
            {
                spawnedWedges[i].color = isActive ? wedgeActiveColor : wedgeNormalColor;
            }
        }
    }
}
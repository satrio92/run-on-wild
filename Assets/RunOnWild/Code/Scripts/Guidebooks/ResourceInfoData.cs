// ============================================================
// FILE: ResourceInfoData.cs
// ============================================================

using UnityEngine;

[CreateAssetMenu(fileName = "NewResourceInfo", menuName = "Guidebook/Resource Info")]
public class ResourceInfoData : ScriptableObject
{
    public string resourceName;
    public Sprite icon;
    [TextArea(2, 4)] public string description;
    [Tooltip("Contoh: \"+10 Health\", \"+15 Hunger\" - bebas teks, tampil apa adanya.")]
    public string effectText;
}
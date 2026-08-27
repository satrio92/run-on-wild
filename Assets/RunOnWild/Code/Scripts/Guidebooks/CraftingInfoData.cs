// ============================================================
// FILE: CraftingInfoData.cs
// ============================================================

using UnityEngine;

[System.Serializable]
public class RequiredResource
{
    public Sprite icon;
    public int amount;
}

[CreateAssetMenu(fileName = "NewCraftingInfo", menuName = "Guidebook/Crafting Info")]
public class CraftingInfoData : ScriptableObject
{
    public string resultName;
    public Sprite resultIcon;
    public RequiredResource[] requiredResources;
}
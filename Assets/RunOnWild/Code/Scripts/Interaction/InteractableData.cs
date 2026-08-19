using UnityEngine;

[CreateAssetMenu(fileName = "InteractableData", menuName = "Items/Interactable")]
public class InteractableData : ScriptableObject
{
    public string name;
    public string description;
    public string interactPrompt = "Press E to interact";
}

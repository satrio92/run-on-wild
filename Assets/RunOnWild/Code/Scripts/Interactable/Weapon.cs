using UnityEngine;

public abstract class Weapon : InteractableBase
{
    [SerializeField] protected GameObject weaponOnPlayer;

    public override void Interact()
    {
        Debug.Log("Interact() di Weapon jalan: " + gameObject.name);
        weaponOnPlayer.SetActive(true);
        DestroySelf();
    }
}
using UnityEngine;

public class Portal : Interactable
{
    [SerializeField] Portal target;


    public override void Interact(PlayerInteraction caller)
    {
        caller.transform.position = target.transform.position;
    }
}

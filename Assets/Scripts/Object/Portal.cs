using UnityEngine;

public class Portal : Interactable
{
    [SerializeField] Portal target;


    public override void Interact(GameObject caller)
    {
        caller.transform.position = target.transform.position;
    }
}

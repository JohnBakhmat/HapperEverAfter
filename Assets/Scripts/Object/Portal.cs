using UnityEngine;
public class Portal : Interactable
{
    [SerializeField] Portal target;
    [SerializeField] Animator onEnterEffectAnimator;

    public override void Interact(PlayerInteraction caller)
    {
        caller.transform.position = target.transform.position;
        onEnterEffectAnimator.SetBool("IsActive", true);
    }
}

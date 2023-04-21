using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public abstract void Interact(PlayerInteraction caller);


    protected void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            collider.GetComponent<PlayerInteraction>().ShowInteractionIcon();
        }
    }

    protected void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            collider.GetComponent<PlayerInteraction>().HideInteractionIcon();
        }
    }
}
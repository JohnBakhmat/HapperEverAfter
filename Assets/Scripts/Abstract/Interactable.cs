using Player;

using UnityEngine;

namespace Abstract {
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] protected bool blockInteraction;
        protected abstract void Interact(PlayerInteraction caller);
    
        public void TryInteract(PlayerInteraction caller)
        {
            if(blockInteraction) return;
            Interact(caller);
        }
    
        protected void OnTriggerEnter2D(Collider2D collider)
        {
            if(blockInteraction) return;
            if (collider.CompareTag("Player"))
            {
                collider.GetComponent<PlayerInteraction>().ShowInteractionIcon();
            }
        }

        protected void OnTriggerExit2D(Collider2D collider)
        {
            if(blockInteraction) return;
            if (collider.CompareTag("Player"))
            {
                collider.GetComponent<PlayerInteraction>().HideInteractionIcon();
            }
        }
    }
}
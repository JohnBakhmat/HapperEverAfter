using System.Collections;

using Abstract;

using Player;

using UnityEngine;

namespace Items {
    public abstract class Item : Interactable
    {
        [SerializeField] protected float cooldownTime = 1f;
        [SerializeField] protected bool canUse = true;
        [SerializeField] public Sprite icon;

        public bool CanUse { get => canUse; }

        protected override void Interact(PlayerInteraction caller)
        {
            var inv = caller.GetComponent<PlayerInventory>();

            if (inv.IsFull) {
                inv.Drop();
            }
            
            inv.PickUp(this);
            PickUp(inv);
        }

        public void PickUp(PlayerInventory inv) {
            transform.position = inv.transform.position;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            gameObject.GetComponent<Rigidbody2D>().simulated = false;
            OnPassiveStart(inv);
        }
        
        public void Drop(PlayerInventory source) {
            gameObject.GetComponent<SpriteRenderer>().enabled = true;
            gameObject.GetComponent<Rigidbody2D>().simulated = true;
            OnPassiveEnd(source);
        }
        
        public void Use(PlayerInventory player)
        {
            if (!canUse) return;
            Action(player);
            StartCoroutine(Cooldown());
        }
        
        protected virtual void Action(PlayerInventory player){}

        protected virtual void OnPassiveStart(PlayerInventory player){}
        protected virtual void OnPassiveEnd(PlayerInventory player){}
        
        IEnumerator Cooldown()
        {
            canUse = false;
            yield return new WaitForSeconds(cooldownTime);
            canUse = true;
        }

    }
}





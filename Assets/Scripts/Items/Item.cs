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
            if (inv.IsFull) return;

            inv.PickUp(this);
            transform.position = caller.transform.position;
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            gameObject.GetComponent<Rigidbody2D>().simulated = false;
        }

        public void Use(PlayerInventory player)
        {
            if (!canUse) return;
            Action(player);
            StartCoroutine(Cooldown());
        }

        protected abstract void Action(PlayerInventory player);

        IEnumerator Cooldown()
        {
            canUse = false;
            yield return new WaitForSeconds(cooldownTime);
            canUse = true;
        }

    }
}





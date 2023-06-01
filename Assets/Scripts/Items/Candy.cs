using Player;

using UnityEngine;

namespace Items {
    public class Candy : Item{
        [SerializeField] protected float damageHeal = 10f;
        
        protected override void Action(PlayerInventory player) {
            var health = player.gameObject.GetComponent<PlayerHealth>();
            health.TakeDamageHeal(damageHeal, gameObject);
        }
    }
}
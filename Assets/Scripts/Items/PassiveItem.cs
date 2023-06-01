using System.Collections.Generic;

using Effects;

using Player;

using UnityEngine;

namespace Items {
    public class PassiveItem : Item {
        [SerializeField] protected List<StatusEffect> effects = new();
        
        protected override void OnPassiveStart(PlayerInventory player) {
            var effectable = player.gameObject.GetComponent<PlayerEffectable>();
            foreach (var effect in effects) {
                effect.ApplyEffect(effectable);
            }
        }

        protected override void OnPassiveEnd(PlayerInventory player) {
            var effectable = player.gameObject.GetComponent<PlayerEffectable>();
            foreach (var effect in effects) {
                effect.RemoveEffect(effectable);
            }
        }
    }
}
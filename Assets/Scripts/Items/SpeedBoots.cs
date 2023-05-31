using System.Collections.Generic;

using Effects;

using Player;

using UnityEngine;

namespace Items {
    public class SpeedBoots : Item {
        [SerializeField]
        private List<StatusEffect> effects = new();

        private void Start() {
            var swiftness = ScriptableObject.CreateInstance<SlownessEffect>();
            var loundness = ScriptableObject.CreateInstance<LoundnessEffect>();
            
            swiftness.Initialize(null, 0f, 1f, isPermanent:true, isHidden:true);
            loundness.Initialize(null, 0f, 1f, isPermanent:true, isHidden:true);
            
            effects.Add(swiftness); 
            effects.Add(loundness);
        }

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
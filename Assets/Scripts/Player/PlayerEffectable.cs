using Abstract;

using Effects;

using UnityEngine;

namespace Player {
    public class PlayerEffectable : Effectable {
        public override void ApplyEffect(StatusEffect effect) {
            effects.Add(effect);
            effect.target = this;
        }

        public override void RemoveEffect(StatusEffect effect) {
            effects.Remove(effect);

            if (effect.target == this) {
                effect.target = null;
            }
        }

        private void Update() {
            foreach (var effect in effects) {
                effect.UpdateEffect();
            }
        }
    }
}
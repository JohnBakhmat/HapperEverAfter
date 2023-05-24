using Abstract;

using Effects;

using UnityEngine;

namespace Player {
    public class PlayerEffectable : Effectable
    {
        public override void ApplyEffect(StatusEffect effect)
        {
            this.Effects.Add(effect);
            effect.target = this;
        }

        public override void RemoveEffect(StatusEffect effect)
        {
            this.Effects.Remove(effect);

            if (effect.target == this)
            {
                effect.target = null;
            }
        }

        void Update()
        {
            foreach (var effect in Effects)
            {
                effect.UpdateEffect();
            }

            if (Input.GetKeyDown(KeyCode.Alpha1)) {
                var effect = ScriptableObject.CreateInstance<SlownessEffect>();
                effect.Initialize(
                    this,
                    5f,
                    10f,
                    false, 
                    false,
                    false,
                    false,
                    false
                );
            }
        }
    }
}
using System.Collections.Generic;

using Effects;

using UnityEngine;

namespace Abstract {
    public abstract class Effectable : MonoBehaviour
    {
        public List<StatusEffect> Effects { get; set; } = new List<StatusEffect>();
        public abstract void ApplyEffect(StatusEffect effect);
        public abstract void RemoveEffect(StatusEffect effect);
    }
}

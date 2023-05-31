using System.Collections.Generic;

using Effects;

using UnityEngine;
using UnityEngine.Serialization;

namespace Abstract {
    public abstract class Effectable : MonoBehaviour
    {
        [SerializeField] public List<StatusEffect> effects = new();
        public abstract void ApplyEffect(StatusEffect effect);
        public abstract void RemoveEffect(StatusEffect effect);
    }
}

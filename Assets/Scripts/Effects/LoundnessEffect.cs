using Player;

using UnityEngine;

namespace Effects {
    public class LoundnessEffect : StatusEffect {
        [SerializeField] private float loundnessModifier = 5f;

        public override void OnApply() {
            var pm = target.gameObject.GetComponent<PlayerMovement>();
            pm.loundness += loundnessModifier;
        }

        public override void OnRemove() {
            var pm = target.gameObject.GetComponent<PlayerMovement>();
            pm.loundness -= loundnessModifier;
        }
    }
}
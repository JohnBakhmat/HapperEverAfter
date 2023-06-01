using Player;

using UnityEngine;

namespace Effects {
    public class QuietnessEffect : StatusEffect {
        [SerializeField] private float loudnessModifier = -15f;
        
        public override void OnApply() {
            var pm = target.gameObject.GetComponent<PlayerMovement>();
            pm.loundness += loudnessModifier;
            if(pm.loundness < 0) pm.loundness = 0;
        }

        public override void OnRemove() {
            var pm = target.gameObject.GetComponent<PlayerMovement>();
            pm.loundness -= loudnessModifier;
            if(pm.loundness < 0) pm.loundness = 0;
        }
    }
}
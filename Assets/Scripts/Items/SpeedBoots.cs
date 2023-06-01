using Effects;

using UnityEngine;

namespace Items {
    public class SpeedBoots : PassiveItem {
        private void Start() {
            var swiftness = ScriptableObject.CreateInstance<SwiftnessEffect>();
            var loundness = ScriptableObject.CreateInstance<LoudnessEffect>();
            
            swiftness.Initialize(null, 0f, 1f, isPermanent:true, isHidden:true);
            loundness.Initialize(null, 0f, 1f, isPermanent:true, isHidden:true);
            
            effects.Add(swiftness); 
            effects.Add(loundness);
        }
    }
}
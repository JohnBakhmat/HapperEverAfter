using Effects;

using UnityEngine;

namespace Items {
    public class Slippers : PassiveItem {
        // Makes the player slower but quieter
        private void Start() {
            var slowness = ScriptableObject.CreateInstance<SlownessEffect>();
            var quietness = ScriptableObject.CreateInstance<QuietnessEffect>();
            
            slowness.Initialize(null, 0f, 1f, isPermanent:true, isHidden:true);
            quietness.Initialize(null, 0f, 1f, isPermanent:true, isHidden:true);
            
            effects.Add(slowness); 
            effects.Add(quietness);
        }
    }
}
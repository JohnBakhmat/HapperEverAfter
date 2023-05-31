using System;

using Player;

using UnityEngine;

namespace Effects
{
    [Serializable]
    public class SlownessEffect : StatusEffect
    {
        [SerializeField] private float speedModifier = 5f;
        
        public override void OnApply() {
            var pm = target.gameObject.GetComponent<PlayerMovement>();
            pm.moveSpeed -= speedModifier;
        }

        public override void OnRemove() {
            var pm = target.gameObject.GetComponent<PlayerMovement>();
            pm.moveSpeed += speedModifier;
        }
    }
}

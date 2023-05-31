using System;

using Player;

using UnityEngine;

namespace Effects
{
    [Serializable]
    public class SlownessEffect : StatusEffect
    {
        private PlayerMovement playerMovement;

        public override void OnTick() { }

        public override void OnApply()
        {
            Debug.Log("Slowness apply");
            playerMovement = target.GetComponent<PlayerMovement>();
            playerMovement.moveSpeed -= power;
        }

        public override void OnRemove()
        {
            Debug.Log("Slowness remove");
            playerMovement.moveSpeed += power;
        }
    }
}

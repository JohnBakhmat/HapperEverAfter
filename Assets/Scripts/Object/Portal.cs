using Abstract;

using Player;

using UnityEngine;

namespace Object {
    public class Portal : Interactable {
        [SerializeField] private Portal target;

        public Portal Target => target;

        [SerializeField] private Animator onEnterEffectAnimator;

        private bool isConnected;

        protected override void Interact(PlayerInteraction caller) {
            if (!isConnected) return;
            caller.transform.position = target.transform.position;
            onEnterEffectAnimator.SetBool("IsActive", true);
        }

        public bool IsConnected => isConnected;

        public void Connect(Portal target) {
            if (IsConnected)
                return;

            this.target = target;
            isConnected = true;
        }

        public void Disconnect() {
            isConnected = false;
            target = null;
        }
    }
}
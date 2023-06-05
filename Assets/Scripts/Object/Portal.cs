using Abstract;

using Player;

using UnityEngine;

namespace Object {
    public class Portal : Interactable {
        [SerializeField] private Portal target;

        [SerializeField] private Animator onEnterEffectAnimator;
        public bool IsConnected => target != null;

        protected override void Interact(PlayerInteraction caller) {
            if (!IsConnected) return;
            caller.transform.position = target.transform.position;
            if (!onEnterEffectAnimator)
                onEnterEffectAnimator.SetBool("IsActive", true);
        }

        private void Start() {
            if (!onEnterEffectAnimator)
                onEnterEffectAnimator = GetComponent<Animator>();
        }

        public void Connect(Portal target) {
            if (IsConnected)
                return;
            this.target = target;
        }

        public void Disconnect() {
            target = null;
        }
    }
}
using Abstract;

using Player;

using UnityEngine;

namespace Object {
    public class Portal : Interactable
    {
        [SerializeField]
        Portal target;

        [SerializeField]
        Animator onEnterEffectAnimator;

        bool _isConnected = false;

        protected override void Interact(PlayerInteraction caller)
        {
            caller.transform.position = target.transform.position;
            onEnterEffectAnimator.SetBool("IsActive", true);
        }

        public bool IsConnected => _isConnected;

        public void Connect(Portal target)
        {
            if (IsConnected)
                return;

            this.target = target;
            _isConnected = true;
        }
    }
}

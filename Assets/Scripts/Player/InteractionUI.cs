using UnityEngine;

namespace Player {
    public class InteractionUI : MonoBehaviour {
        [SerializeField] private Sprite shown;
        [SerializeField] private Sprite hidden;
        [SerializeField] private SpriteRenderer sr;

        [SerializeField] private PlayerController pc;
        private bool isShown;

        public bool IsShown {
            set {
                isShown = value;
                sr.sprite = isShown ? shown : hidden;
            }
        }

        private void Start() {
            if (!pc)
                pc = gameObject.GetComponentInParent<PlayerController>();
        }

        private void Update() {
            sr.flipX = !pc.IsFacingRight;
        }
    }
}
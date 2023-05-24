using UnityEngine;

namespace Player {
    public class InteractionUI : MonoBehaviour
    {

        [SerializeField] private Sprite shown;
        [SerializeField] private Sprite hidden;
        [SerializeField] private SpriteRenderer sr;

        [SerializeField] private PlayerController pc;
        private bool _isShown;

        public bool isShown
        {
            get => _isShown;
            set
            {
                _isShown = value;

                if (_isShown)
                {
                    sr.sprite = shown;
                }
                else
                {
                    sr.sprite = hidden;
                }

            }
        }

        void Start()
        {
            if (!pc)
                pc = this.gameObject.GetComponentInParent<PlayerController>();


        }

        void Update()
        {
            if (!pc.IsFacingRight)
            {
                sr.flipX = true;
            }
            else
            {
                sr.flipX = false;
            }
        }

    }
}
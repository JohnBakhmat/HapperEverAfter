using Player;

using UnityEngine;

namespace Abstract {
    public class Hideable : Interactable
    {

        [SerializeField] private Sprite hiddenSprite;
        [SerializeField] private Sprite defaultSprite;
        [SerializeField] private SpriteRenderer sr;
        private bool isPlayerInside;

        private void Start()
        {
            if (!sr)
            {
                sr = this.GetComponent<SpriteRenderer>();
            }
        }


        protected override void Interact(PlayerInteraction caller)
        {
            if (!isPlayerInside)
            {
                caller.Hide(this);
                sr.sprite = hiddenSprite;
            }
            else
            {
                caller.UnHide();
                sr.sprite = defaultSprite;
            }


            isPlayerInside = !isPlayerInside;
        }
    }
}

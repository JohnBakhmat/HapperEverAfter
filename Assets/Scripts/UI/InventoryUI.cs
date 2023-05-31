using Player;

using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private GameObject slot;
        [SerializeField] private GameObject border;
        [SerializeField] private Color emptyColor = Color.HSVToRGB(246, 38, 20);
        [SerializeField] private Color fullColor = Color.white;

        [Header("Sprites")]
        [SerializeField] private Sprite emptyBorder;
        [SerializeField] private Sprite fullBorder;

        private AudioSource audioSource;
        private Image image;
        private Image borderImage;

        private CooldownState currentCooldownState = CooldownState.Ready;
        private CooldownState previousCooldownState = CooldownState.Ready;

        private enum CooldownState
        {
            Ready,
            Cooldown
        }


        private void Update()
        {
            if (inventory.IsEmpty)
            {
                image.color = emptyColor;
                image.sprite = null;
                return;
            }
            var item = inventory.items[0];

            if (item.CanUse)
            {
                currentCooldownState = CooldownState.Cooldown;
                borderImage.sprite = emptyBorder;
            }
            else
            {
                currentCooldownState = CooldownState.Ready;
                image.color = fullColor;
                borderImage.sprite = fullBorder;

                if (currentCooldownState != previousCooldownState)
                {
                    audioSource.Play();
                }
            }
            image.sprite = item.icon;

            previousCooldownState = currentCooldownState;
        }

        private void Start()
        {
            image = slot.GetComponent<Image>();
            borderImage = border.GetComponent<Image>();
            audioSource = GetComponent<AudioSource>();
            image.preserveAspect = true;
        }
    }
}

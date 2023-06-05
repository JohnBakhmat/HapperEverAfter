using System;

using Player;

using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class HealthBar : MonoBehaviour {
        [SerializeField] private Image image;
        [SerializeField] private PlayerHealth player;

        [SerializeField]
        private SerializableDictionary<int, Sprite> sprites = new();

        private void Start() {
            FindPlayer();
        }

        private void FindPlayer() {
            if (!player) {
                player = FindObjectOfType<PlayerHealth>();
            }
        }

        private void Update() {
            FindPlayer();
            image.sprite = GetSprite();
        }
        
        
        private Sprite GetSprite() {
            var sprite = sprites.items[0].value;

            foreach (var pair in sprites.items) {
                if (pair.key >= player.Health) {
                    sprite = pair.value;
                }
                else {
                    return sprite;
                }
            }

            return sprite;
        }
    }
}

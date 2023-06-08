using UnityEngine;

namespace UI {
    public class DetectionUI : MonoBehaviour {
        [SerializeField] private float progress = 0f;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private SerializableDictionary<float, Sprite> sprites = new();

        public void SetDetectionProgress(float progress) {
            this.progress = progress;
            spriteRenderer.sprite = GetSprite();
        }
        
        private Sprite GetSprite() {
            var sprite = sprites.items[0].value;
            foreach (var pair in sprites.items)
                if (pair.key <= progress)
                    sprite = pair.value;
                else
                    return sprite;
            return sprite;
        }
    }
}
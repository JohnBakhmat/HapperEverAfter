using UnityEngine;

namespace UI {
    public class DetectionUI : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer spriteRenderer;

        public void SetDetectionProgress(float progress)
        {
            spriteRenderer.color = Color.Lerp(Color.green, Color.red, progress);
        }
    }
}

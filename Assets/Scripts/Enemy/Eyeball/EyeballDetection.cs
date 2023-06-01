using Player;

using UnityEngine;

namespace Enemy.Eyeball {
    public class EyeballDetection : Detector {
        [SerializeField] private Vector2 mainRay;
        [SerializeField] private int rayCount = 10;
        [SerializeField] private float rayAngle = 30f;
        [SerializeField] private float rayDistance = 10f;
        [SerializeField] private float detectionGain = 0.2f;
        [SerializeField] private LayerMask layer;

        public void Flip(bool flip) {
            mainRay.x = flip ? -Mathf.Abs(mainRay.x) : Mathf.Abs(mainRay.x);
        }

        protected override void Detect() {
            var angle = -rayAngle / 2f;
            for (var i = 0; i <= rayCount; i++) {
                var direction = Quaternion.Euler(0f, 0f, angle) * mainRay;
                var detectionPower = (rayCount / 2f - Mathf.Abs(i - rayCount / 2f)) * detectionGain;
                var hitCollider = Physics2D
                    .Raycast(transform.position, direction, rayDistance, layer)
                    .collider;
                if (hitCollider && hitCollider.gameObject.CompareTag("Player")) {
                    var ps = hitCollider.gameObject.GetComponent<PlayerStealth>();
                    if (!ps.IsHidden) AddDetectionProgress(detectionPower);
                }

                angle += rayAngle / rayCount;
            }
        }
    }
}
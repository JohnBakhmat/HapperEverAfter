using Enemy.Eyeball;
using Player;
using UnityEngine;

namespace Enemy.Ear {
    public class EarDetection : Detector {

        [SerializeField] private float spreadAngle = 360f;
        [SerializeField] private float detectionRange;
        [SerializeField] private float raycastDensity;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private Vector2 raycastOrigin;
        [SerializeField] private float detectionPowerGain = 2f;

        protected override void Detect() {
            var raycastAngle = spreadAngle / raycastDensity;
            
            for (var i = 0; i < raycastDensity; i++) {
                var direction = Quaternion.Euler(0f, 0f, raycastAngle * i) * raycastOrigin;
                var hitCollider = Physics2D.Raycast(transform.position, direction, detectionRange,
                    playerLayer
                ).collider;
                
                Debug.DrawRay(transform.position, direction.normalized * detectionRange, Color.green);
                
                if (hitCollider
                    && hitCollider.gameObject.CompareTag("Player")) {
                    var ps = hitCollider.gameObject.GetComponent<PlayerStealth>();
                    if (!ps.IsHidden && ps.IsLoud)
                    {
                        var distance = Vector2.Distance(transform.position, hitCollider.transform.position);
                        var detectionPower = detectionPowerGain / distance;
                        AddDetectionProgress(detectionPower);
                    }
                }
            }
        }
    }
}
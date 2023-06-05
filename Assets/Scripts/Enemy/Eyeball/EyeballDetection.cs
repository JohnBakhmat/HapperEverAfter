using System;

using Player;

using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace Enemy.Eyeball {
    public class EyeballDetection : Detector {
        [SerializeField] private Vector2 mainRay;
        [SerializeField] private int rayCount = 10;
        [SerializeField] private float rayAngle = 30f;
        [SerializeField] private float rayDistance = 10f;
        [SerializeField] private float detectionGain = 0.2f;
        [SerializeField] private LayerMask layer;
        [FormerlySerializedAs("light")] public Transform lightBeam;

        private void Start() {
            if (lightBeam)
                lightBeam = gameObject.GetComponentInParent<Transform>().GetComponentInChildren<Light2D>().transform;
        }

        public void Flip(bool flip) {
            mainRay.x = flip ? -Mathf.Abs(mainRay.x) : Mathf.Abs(mainRay.x);

            if (lightBeam)
                lightBeam.transform.rotation = new Quaternion(
                    lightBeam.transform.rotation.x,
                    lightBeam.transform.rotation.y,
                    !flip ? -Math.Abs(lightBeam.transform.rotation.z) : Math.Abs(lightBeam.transform.rotation.z),
                    lightBeam.transform.rotation.w);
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
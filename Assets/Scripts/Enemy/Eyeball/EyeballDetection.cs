using System;
using System.Collections.Generic;

using UnityEngine;

namespace Enemy.Eyeball {
    public class EyeballDetection : Detector {
        [SerializeField] private Vector2 mainRay;
        [SerializeField] private int rayCount = 10;
        [SerializeField] private float rayAngle = 30f;
        [SerializeField] private float rayDistance = 10f;
        [SerializeField] private float detectionGain = 0.2f;

        public void Flip(bool flip) {
            mainRay.x = flip ? -Mathf.Abs(mainRay.x) : Mathf.Abs(mainRay.x);
        }

        protected override void Detect() {
            var angle = -rayAngle / 2f;
            // var list = new List<float>();
            for (var i = 0; i <= rayCount; i++) {
                var direction = Quaternion.Euler(0f, 0f, angle) * mainRay;
                var detectionPower = (rayCount / 2f - Mathf.Abs(i - rayCount / 2f)) * detectionGain;
                var hit = Physics2D.Raycast(transform.position, direction, rayDistance);
                // Debug.DrawRay(transform.position, direction.normalized * rayDistance, Color.green);
                // list.Add(detectionPower);
                if (hit.collider 
                    && hit.collider.gameObject.CompareTag("Player")
                    && IsDetectable(hit.collider.gameObject.GetComponent<PlayerInteraction>())
                   ){
                    AddDetectionProgress(detectionPower);
                }
                angle += rayAngle / rayCount;
            }
            // Debug.Log($"{string.Join("|", list.ToArray())}");
        }
    }
}
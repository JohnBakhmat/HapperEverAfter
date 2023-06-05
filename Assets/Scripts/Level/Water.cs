using System;

using Player;

using UnityEngine;

namespace Level {
    public class Water : MonoBehaviour {
        protected void OnTriggerStay2D(Collider2D other) {
            if(other.CompareTag("Player")) {
                PlayerHealth health;
                var hasHealth = other.TryGetComponent<PlayerHealth>(out health);
                if (hasHealth) {
                    health.TakeDamageHeal(+10f, gameObject);
                }
            }
        }
    }
}
using Player;

using UnityEngine;

namespace Level {
    public class Water : MonoBehaviour {
        [SerializeField] private float damage = 10f;
        protected void OnTriggerStay2D(Collider2D other) {
            if(other.CompareTag("Player")) {
                var hasHealth = other.TryGetComponent(out PlayerHealth health);
                if (hasHealth) {
                    health.TakeDamage(damage, "Water");
                }
            }
        }
    }
}
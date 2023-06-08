using System;

using UI;

using UnityEngine;

namespace Player {
    public class PlayerHealth : MonoBehaviour {
        [SerializeField] private PlayerDeath death;
        [SerializeField] private float health = 100f;
        public float Health => health;

        private void Start() {
            if(!death) death = gameObject.GetComponent<PlayerDeath>();
        }
        
        public void TakeDamageHeal(float amount, GameObject source) {
            if (amount < 0) {
                TakeDamage(Math.Abs(amount),source);
            }
            else {
                Heal(Math.Abs(amount), source);
            }
        }

        public void TakeDamage(float amount, GameObject source) {
            health -= amount;
            if (health <= 0f) death.Die(source.name);
        }

        public void Heal(float amount, GameObject source) {
            health += amount;
            if (health > 100f) health = 100f;
        }
        
    }
}
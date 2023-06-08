using UI;

using UnityEngine;
using UnityEngine.Serialization;

namespace Player {
    public class PlayerDeath : MonoBehaviour {
        [SerializeField] private DeathScreen deathScreen;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerInteraction interaction;


        public void Die(string killer = "Cringe") {
            rb.bodyType = RigidbodyType2D.Static;
            movement.enabled = false;
            interaction.enabled = false;
            deathScreen.Trigger(killer);
        }

        
        private void Update() {
            //DEBUG
            if (Input.GetKeyDown(KeyCode.O)) Die();

            if (!deathScreen) {
                deathScreen = FindObjectOfType<DeathScreen>();
            }
        }
    }
}
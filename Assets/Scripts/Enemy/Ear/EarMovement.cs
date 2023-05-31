using UnityEngine;
using Pathfinding;
namespace Enemy.Ear {
    public class EarMovement: MonoBehaviour {
    
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private float jumpCooldown = 1f;
        [SerializeField] private float jumpCooldownTimer = 0f;
        [SerializeField] private float jumpDistance = 5f;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private AIPath aiPath;

        private bool isJumping = false;
        
        private void Update() {
            if (jumpCooldownTimer > 0f) {
                jumpCooldownTimer -= Time.deltaTime;
            }
            else if (aiPath.reachedEndOfPath) {
                isJumping = true;
            }

            if (Input.GetKeyDown(KeyCode.K)) {
                isJumping = true;
            }
        }
        
        private void FixedUpdate() {
            if (isJumping) {
                Jump();
                isJumping = false;
            }
        }

        private void Jump() {
            var direction = aiPath.desiredVelocity.normalized;
            var jumpVector = direction * jumpDistance;
            rb.AddForce(jumpVector, ForceMode2D.Impulse);
            jumpCooldownTimer = jumpCooldown;
        }
        
    }
}

//TODO: Ear should be able to jump like a slime in terraria 
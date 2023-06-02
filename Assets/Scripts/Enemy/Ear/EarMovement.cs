using UnityEngine;

using Pathfinding;

namespace Enemy.Ear {
    public class EarMovement : MonoBehaviour {
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private float yJumpForce = 5f;
        [SerializeField] private float jumpCooldown = 1f;
        [SerializeField] private float jumpCooldownTimer = 0f;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private AIPath aiPath;

        private bool isJumping;
        private bool canJump => jumpCooldownTimer == 0;

        private void Update() {
            if (jumpCooldownTimer > 0f)
                jumpCooldownTimer -= Time.deltaTime;
            else
                jumpCooldownTimer = 0f;

            if (Input.GetKeyDown(KeyCode.K)) isJumping = true;
        }

        private void FixedUpdate() {
            if (isJumping && canJump) {
                Jump();
                isJumping = false;
            }
        }

        private void Jump() {
            var direction = new Vector3(
                aiPath.targetDirection.normalized.x, 
                aiPath.targetDirection.normalized.y * yJumpForce, 
                0f
                );
            Debug.Log($"{direction}");
            var jumpVector = direction * jumpForce;
            rb.AddForce(jumpVector, ForceMode2D.Impulse);
            jumpCooldownTimer = jumpCooldown;
        }
    }
}

//TODO: Ear should be able to jump like a slime in terraria 
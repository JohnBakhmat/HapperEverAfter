using System;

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
        [SerializeField] private EarDetection detection;
        [SerializeField] private Transform idlePosition;
        [SerializeField] private AIDestinationSetter destinationSetter;
        
        private bool isJumping;
        private bool canJump => jumpCooldownTimer == 0;

        private void Start() {
            rb = GetComponent<Rigidbody2D>();
            aiPath = GetComponent<AIPath>();
            detection = GetComponentInChildren<EarDetection>();
            idlePosition = new GameObject("IdlePosition").transform;
            idlePosition.position = transform.position;
            destinationSetter = GetComponent<AIDestinationSetter>();
        }

        private void Update() {
            if (jumpCooldownTimer > 0f)
                jumpCooldownTimer -= Time.deltaTime;
            else
                jumpCooldownTimer = 0f;

            if (detection.dState == DetectionState.Detected) Chase();

            var distanceBack = Vector2.Distance(transform.position, idlePosition.position);
            Debug.Log(distanceBack);
            if (detection.dState == DetectionState.Lost 
                &&  distanceBack > 4f
                ) ReturnToIdle();
        }

        private void Chase() {
            destinationSetter.target = GameObject.FindGameObjectWithTag("Player").transform;
            isJumping = true;
        }
        private void ReturnToIdle() {
            destinationSetter.target = idlePosition;
            isJumping = true;
        }

        private void FixedUpdate() {
            if (isJumping && canJump) {
                Jump();
                isJumping = false;
            }
        }

        private void Jump() {
            var up = aiPath.targetDirection.normalized.y > 0 ? 1 : -1;
            
            
            var direction = new Vector3(
                aiPath.targetDirection.normalized.x * jumpForce, 
                up * yJumpForce, 
                0f
                );

            rb.AddForce(direction, ForceMode2D.Impulse);
            jumpCooldownTimer = jumpCooldown;
        }
    }
}

//TODO: Ear should be able to jump like a slime in terraria 
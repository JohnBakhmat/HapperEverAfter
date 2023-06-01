using System;

using UnityEngine;

namespace Object {
    public class JumpPad : MonoBehaviour {
        [SerializeField] private float jumpForce = 10f;

        private void OnCollisionEnter2D(Collision2D other) {
            if (other.gameObject.CompareTag("Player")) {
                var rigidbody2D = other.gameObject.GetComponent<Rigidbody2D>();
                rigidbody2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }
}
using UnityEngine;

namespace Player {
    public class Shadow : MonoBehaviour {
        [SerializeField] private SpriteRenderer sr;

        public void SetActive(bool active) {
            sr.enabled = active;
        }
    }
}
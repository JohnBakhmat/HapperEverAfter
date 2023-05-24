using UnityEngine;

namespace Player {
    public class Shadow : MonoBehaviour
    {

        [SerializeField] SpriteRenderer sr;

        public void SetActive(bool active)
        {
            sr.enabled = active;
        }
    }
}

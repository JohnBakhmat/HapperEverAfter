using UnityEngine;

namespace Object {
    public class PlayerSpawner : MonoBehaviour {
        [SerializeField] private GameObject player;
    
        private void Start() {
            Instantiate(player, transform.position, Quaternion.identity);
        }
    }
}

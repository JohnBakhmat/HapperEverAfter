using System.Collections.Generic;

using UnityEngine;

namespace Items {
    public class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private List<GameObject> items = new();
        
        private void Start() {
            var random = new System.Random();
            var index = random.Next(items.Count);
            var item = items[index];
            Instantiate(item, transform.position, Quaternion.identity);
        }
    }
}

using Enemy.Eyeball;

using LDtkUnity;

using UnityEngine;

namespace Object {
    public class EyeSpawner : MonoBehaviour {
        [SerializeField] private new GameObject gameObject;

        private void Start() {
            var eye = Instantiate(gameObject, transform.position, Quaternion.identity);
            eye.GetComponent<EyeballMovement>().ldtkFields = GetComponent<LDtkFields>();
        }
    }
}
using System;

using UI;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Level {
    public class Finish : MonoBehaviour {
        [SerializeField] private FinishScreen finishScreen; 
        
        protected void OnTriggerEnter2D(Collider2D other) {
            if (other.gameObject.CompareTag("Player")) {
                Time.timeScale = 0;
                finishScreen.Show();
            }
        }

        private void Update() {
            if (!finishScreen) {
                finishScreen = FindObjectOfType<FinishScreen>();
            }
        }
    }
}
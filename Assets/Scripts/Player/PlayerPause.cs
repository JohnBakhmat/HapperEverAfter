using UnityEngine;

namespace Player {
    public class PlayerPause : MonoBehaviour {
        public PauseScreen pauseScreen;
        public bool isPaused = false;

        private void Update() {
            if (Input.GetButtonDown("Pause")) {
                if (isPaused)
                    Unpause();
                else
                    Pause();
            }
        }
        
        public void Unpause() {
            isPaused = false;
            Time.timeScale = 1f;
            pauseScreen.gameObject.SetActive(false);
        }

        public void Pause() {
            isPaused = true;
            Time.timeScale = 0f;
            pauseScreen.gameObject.SetActive(true);
        }
        
    }
}
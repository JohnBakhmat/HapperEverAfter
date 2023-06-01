using UI;

using UnityEngine;

namespace Player {
    public class PlayerPause : MonoBehaviour {
        public PauseScreen pauseScreen;
        public bool isPaused;

        private void Update() {
            if (Input.GetButtonDown("Pause")) {
                if (isPaused)
                    Unpause();
                else
                    Pause();
            }
        }

        private void Start() {
            if (!pauseScreen) {
                pauseScreen = FindObjectOfType<PauseScreen>();
            }
        }

        public void Unpause() {
            isPaused = false;
            Time.timeScale = 1f;
            pauseScreen.Hide();
        }

        public void Pause() {
            isPaused = true;
            Time.timeScale = 0f;
            pauseScreen.Show();
        }
    }
}
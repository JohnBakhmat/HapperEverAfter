using TMPro;

using UnityEngine;

using static UnityEngine.SceneManagement.SceneManager;

namespace UI {
    public class DeathScreen : Menu {
        [SerializeField] private TextMeshProUGUI deathText;

        public void Trigger(string killer) {
            deathText.text = killer;
            Show();
        }


        public void Restart() {
            Hide();
            var currentScene = GetActiveScene();
            LoadScene(currentScene.name);
        }

        public void GoToMainMenu() {
            LoadScene("Scenes/Start");
        }
    }
}
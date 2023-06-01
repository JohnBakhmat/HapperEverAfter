using UnityEngine;

namespace UI {
    public class PauseScreen : Menu {
        public void GoToMainMenu() {
            Debug.Log("Go to main menu");
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Start");
        }
    }
}

using UnityEngine.SceneManagement;
namespace UI {
    public class PauseScreen : Menu {
        public void GoToMainMenu() {
            SceneManager.LoadSceneAsync("Start");
            SceneManager.UnloadSceneAsync("Level");
        }
    }
}
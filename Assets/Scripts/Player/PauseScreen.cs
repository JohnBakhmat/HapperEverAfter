using UnityEngine;

namespace Player {
    public class PauseScreen : MonoBehaviour {
        
        public void GoToMainMenu()
        {
            Debug.Log("Go to main menu");
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Start");
        }
    }
}
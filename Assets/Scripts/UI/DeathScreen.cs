using TMPro;

using UnityEngine;

using static UnityEngine.SceneManagement.SceneManager;

namespace UI {
    public class DeathScreen : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI deathText;

        public void Trigger(string killer)
        {
            deathText.text = killer;
            gameObject.SetActive(true);
        }


        public void Restart()
        {
            gameObject.SetActive(false);
            var currentScene = GetActiveScene();
            LoadScene(currentScene.name);
        }

        public void GoToMainMenu()
        {
            Debug.Log("Go to main menu");
            LoadScene("Scenes/Start");
        }
    }
}

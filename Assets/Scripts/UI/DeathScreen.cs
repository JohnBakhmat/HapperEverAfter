using TMPro;

using UnityEngine;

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


            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }

        public void GoToMainMenu()
        {
            Debug.Log("Go to main menu");
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scenes/Start");
        }
    }
}

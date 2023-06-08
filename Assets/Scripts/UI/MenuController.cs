using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI {
    public class MenuController : MonoBehaviour {
        public void OnPlay() {
            SceneManager.LoadScene("Level");
        }

        public void OnClose() {
            Application.Quit();
        }
    }
}
using Unity.VisualScripting;

using UnityEngine;

using static UnityEngine.SceneManagement.SceneManager;

namespace UI {
    public class FinishScreen : Menu {
        public void GoToMainMenu() {
            LoadScene("Scenes/Start");
        }
    }


    [RequireComponent(typeof(CanvasGroup))]
    public class Menu : MonoBehaviour {
        [SerializeField] private CanvasGroup group;

        public void Hide() {
            group.alpha = 0;
            group.interactable = false;
            group.blocksRaycasts = false;
        }
        
        public void Show() {
            group.alpha = 1;
            group.interactable = true;
            group.blocksRaycasts = true;
        }
        
        private void Start() {
            group = GetComponent<CanvasGroup>();
            Hide();
        }
    }
}
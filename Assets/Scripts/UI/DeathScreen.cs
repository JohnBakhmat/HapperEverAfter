using UnityEngine;
using TMPro;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI deathText;

    public void Trigger(string killer)
    {
        deathText.text = killer;
        this.gameObject.SetActive(true);
    }


    public void Restart()
    {
        this.gameObject.SetActive(false);


        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void GoToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    }
}

using Player;

using UI;

using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private DeathScreen deathScreen;

    public void Die()
    {
        Die("Cringe");
    }


    public void Die(string killer)
    {

        this.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        this.gameObject.GetComponent<PlayerMovement>().enabled = false;
        this.gameObject.GetComponent<PlayerInteraction>().enabled = false;
        deathScreen.Trigger(killer);
    }


    void Update()
    {
        //DEBUG
        if (Input.GetKeyDown(KeyCode.O))
        {
            Die();
        }
    }
}
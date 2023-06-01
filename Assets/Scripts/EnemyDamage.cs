using Player;

using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private float touchDamage;

    protected void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            collider.GetComponent<PlayerHealth>().TakeDamageHeal(touchDamage, this.gameObject);
        }
    }
}

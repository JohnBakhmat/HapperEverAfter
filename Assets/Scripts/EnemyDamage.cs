using Player;

using UnityEngine;

public class EnemyDamage : MonoBehaviour {
    [SerializeField] private float touchDamage;

    protected void OnTriggerEnter2D(Collider2D collider) {
        if (collider.CompareTag("Player")) {
            var isHidden = collider.GetComponent<PlayerStealth>().IsHidden;
            if (!isHidden)
                collider.GetComponent<PlayerHealth>().TakeDamage(touchDamage, gameObject.name);
        }
    }
}
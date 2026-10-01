using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float dano = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Damageable damageable = collision.gameObject.GetComponent<Damageable>();

        if (damageable != null)
            damageable.ReceberDano(dano);
    }
}
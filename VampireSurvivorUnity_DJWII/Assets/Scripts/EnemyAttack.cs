using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float dano = 10f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Damageable damageable = collision.gameObject.GetComponent<Damageable>();

        if (damageable != null)
            damageable.ReceberDano(dano);
    }
}
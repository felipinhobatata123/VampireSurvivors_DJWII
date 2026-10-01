using UnityEngine;

public class Dano : MonoBehaviour
{
    Personagem player;
    Enemy Inimigo;
    [SerializeField]private int DanoDoAtaque;

    [SerializeField]private int DanoDoPlayer;
    public void OnTriggerEnter2D(Collider2D collider)
    {
        player = collider.gameObject.transform.GetComponent<Personagem>();
        Inimigo = collider.gameObject.transform.GetComponent<Enemy>();
        
        if(collider.gameObject.CompareTag("Player") && this.gameObject.CompareTag("Dano"))
        {
            player.ReceberDano(DanoDoAtaque);
        }

        if(collider.gameObject.CompareTag("Enemy")&& this.gameObject.CompareTag("AtaqueDoPlayer"))
        {
            Inimigo.ReceberDano(DanoDoPlayer);
        }
    }
}

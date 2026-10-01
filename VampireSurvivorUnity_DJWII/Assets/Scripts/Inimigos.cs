using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float velocidade = 2f;

    [SerializeField]private int PontosDeVida;

    private Transform player;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    private void Update()
    {
        if (player == null)
            return;

        Vector2 direcao = (player.position - transform.position).normalized;

        transform.position += (Vector3)direcao * velocidade * Time.deltaTime;
    }

    public void ReceberDano(int Dano)
    {
        PontosDeVida = PontosDeVida - Dano;
    }
}


//Inimigo

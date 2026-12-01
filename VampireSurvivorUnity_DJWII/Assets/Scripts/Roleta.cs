using UnityEngine;
using System.Collections;

public class Roleta : MonoBehaviour
{
    private float Numero;

    private float Ganho;
    [SerializeField]private Personagem player;
    [SerializeField]private Transform Jogador;

    private bool PodeGirar = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Cobrar()
    {
        if(player.Dinheiro >= 100 && PodeGirar == true)
        {
            PodeGirar = false;
           player.Dinheiro = player.Dinheiro - 100;
           Debug.Log("GIROU");
            StartCoroutine(Girar());
        }
        else
        {
            Debug.Log("Dinheiro insuficiente");
        }
    }


    IEnumerator Girar()
    {
        Numero = Random.Range(1, 20);
        
        Ganho = Random.Range(1250, 3000);
        
        yield return new WaitForSeconds(5f);
        
        if(Numero >= 0 && Numero <= 5)
        {
            player.Dinheiro = player.Dinheiro + Ganho;
        }

        if(Numero > 5 && Numero <= 8)
        {
            Instantiate(GameObject.Find("Bau"), Jogador.position, Jogador.rotation);
        }
        
        if(Numero > 8)
        {
            player.Dinheiro = 0;
            Debug.Log($"Dinheiro do Player: {player.Dinheiro}");
        }

        PodeGirar = true;
    }
}

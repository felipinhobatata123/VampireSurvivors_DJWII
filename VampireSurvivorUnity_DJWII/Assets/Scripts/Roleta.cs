using UnityEngine;
using System.Collections;

public class Roleta : MonoBehaviour
{
    [SerializeField] private Personagem player;

    private bool PodeGirar = true;

    public void Cobrar()
    {
        if (player == null)
            return;

        if (player.Dinheiro >= 100 && PodeGirar)
        {
            PodeGirar = false;

            player.Dinheiro -= 100;

            Debug.Log("GIROU");

            StartCoroutine(Girar());
        }
        else
        {
            Debug.Log("Dinheiro insuficiente");
        }
    }

    private IEnumerator Girar()
    {
        int numero = Random.Range(1, 20);

        float ganho = Random.Range(1250f, 3000f);

        yield return new WaitForSeconds(5f);

        if (numero <= 5)
        {
            player.GanharDinheiro(ganho);

            Debug.Log("Você ganhou dinheiro: " + ganho);
        }
        else
        {
            player.Dinheiro = 0;

            Debug.Log("Você perdeu todo o seu dinheiro.");
        }

        PodeGirar = true;
    }
}
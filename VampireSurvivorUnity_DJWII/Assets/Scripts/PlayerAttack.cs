using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject projetilPrefab;
    [SerializeField] private float intervaloAtaque = 1f;
    [SerializeField] private float velocidadeTiro = 8f;
    [SerializeField] private float dano = 25f;
    [SerializeField] private float alcance = 10f;

    private float tempoAtaque;

    private void Update()
    {
        tempoAtaque -= Time.deltaTime;

        if (tempoAtaque <= 0f)
        {
            Atacar();
            tempoAtaque = intervaloAtaque;
        }
    }

    private void Atacar()
    {
        GameObject[] inimigos = GameObject.FindGameObjectsWithTag("Enemy");

        GameObject alvo = null;
        float menorDistancia = alcance;

        foreach (GameObject inimigo in inimigos)
        {
            float distancia = Vector2.Distance(
                transform.position,
                inimigo.transform.position
            );

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                alvo = inimigo;
            }
        }

        if (alvo == null)
            return;

        GameObject tiro = Instantiate(
            projetilPrefab,
            transform.position,
            Quaternion.identity
        );

        StartCoroutine(MoverTiro(tiro, alvo));
    }

    private IEnumerator MoverTiro(GameObject tiro, GameObject alvo)
    {
        while (tiro != null && alvo != null)
        {
            Vector2 direcao =
                (alvo.transform.position - tiro.transform.position).normalized;

            tiro.transform.position +=
                (Vector3)direcao * velocidadeTiro * Time.deltaTime;

            if (Vector2.Distance(
                tiro.transform.position,
                alvo.transform.position
            ) < 0.3f)
            {
                Damageable damageable =
                    alvo.GetComponent<Damageable>();

                if (damageable != null)
                {
                    damageable.ReceberDano(dano);
                }

                Destroy(tiro);

                yield break;
            }

            yield return null;
        }

        if (tiro != null)
        {
            Destroy(tiro);
        }
    }
}
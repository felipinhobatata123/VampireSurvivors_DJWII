using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [Header("Configuração do ataque")]

    [SerializeField] private GameObject projetilPrefab;
    [SerializeField] private float intervaloAtaque = 1f;
    [SerializeField] private float velocidadeTiro = 8f;
    [SerializeField] private float dano = 25f;
    [SerializeField] private float alcance = 10f;

    private float tempoAtaque;
    private bool armaAtiva;

    public void Ativar()
    {
        if (armaAtiva)
            return;

        armaAtiva = true;
        tempoAtaque = 0.1f;
    }

    private void Update()
    {
        if (!armaAtiva || Time.timeScale <= 0f)
            return;

        tempoAtaque -= Time.deltaTime;

        if (tempoAtaque <= 0f)
        {
            Atacar();
            tempoAtaque = Mathf.Max(0.05f, intervaloAtaque);
        }
    }

    private void Atacar()
    {
        if (projetilPrefab == null)
        {
            Debug.LogError("Prefab do projétil não configurado no PlayerAttack.");
            return;
        }

        GameObject[] inimigos =
            GameObject.FindGameObjectsWithTag("Enemy");

        GameObject alvo = null;
        float menorDistancia = alcance;

        foreach (GameObject inimigo in inimigos)
        {
            if (inimigo == null)
                continue;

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
            // Impede que o projétil continue funcionando durante a pausa.
            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }

            Vector2 direcao = (
                (Vector2)alvo.transform.position -
                (Vector2)tiro.transform.position
            ).normalized;

            tiro.transform.position +=
                (Vector3)direcao * velocidadeTiro * Time.deltaTime;

            if (Vector2.Distance(
                tiro.transform.position,
                alvo.transform.position
            ) < 0.3f)
            {
                Damageable damageable =
                    alvo.GetComponent<Damageable>();

                if (damageable == null)
                    damageable = alvo.GetComponentInParent<Damageable>();

                if (damageable != null)
                    damageable.ReceberDano(dano);

                Destroy(tiro);
                yield break;
            }

            yield return null;
        }

        if (tiro != null)
            Destroy(tiro);
    }
}
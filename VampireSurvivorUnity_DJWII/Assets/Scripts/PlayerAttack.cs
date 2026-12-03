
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

    [Header("Progressão da arma")]

    [SerializeField, Range(0f, 0.9f)]
    private float reducaoCooldownPorNivelPar = 0.10f;

    [SerializeField, Min(0f)]
    private float aumentoDanoPorNivelImpar = 0.20f;

    [SerializeField, Min(0.01f)]
    private float cooldownMinimo = 0.1f;

    [Header("Visual do projétil")]
    [SerializeField] private float ajusteRotacaoSprite = 0f;

    private float tempoAtaque;
    private float intervaloAtaqueAtual;
    private float danoAtual;

    private int nivel;
    private bool armaAtiva;

    private Personagem personagem;

    public int Nivel => nivel;

    private void Awake()
    {
        personagem = GetComponentInParent<Personagem>();

        if (personagem == null)
            personagem = FindFirstObjectByType<Personagem>();

        AtualizarAtributos();
    }

    public void Ativar()
    {
        if (armaAtiva)
            return;

        armaAtiva = true;
        tempoAtaque = 0.1f;
    }

    public void MelhorarNivel()
    {
        nivel++;

        AtualizarAtributos();

        if (!armaAtiva)
        {
            Ativar();
        }
        else
        {
            tempoAtaque = Mathf.Min(
                tempoAtaque,
                intervaloAtaqueAtual
            );
        }
    }

    public void AtualizarBonusGlobais()
    {
        AtualizarAtributos();

        if (armaAtiva)
        {
            tempoAtaque = Mathf.Min(
                tempoAtaque,
                intervaloAtaqueAtual
            );
        }
    }

    private void AtualizarAtributos()
    {
        int melhoriasCooldown = nivel / 2;

        int melhoriasDano = Mathf.Max(
            0,
            (nivel - 1) / 2
        );

        float multiplicadorCooldown =
            1f - melhoriasCooldown * reducaoCooldownPorNivelPar;

        float multiplicadorDanoLocal =
            1f + melhoriasDano * aumentoDanoPorNivelImpar;

        float bonusCooldown = personagem != null
            ? personagem.MultiplicadorCooldown
            : 1f;

        float bonusDano = personagem != null
            ? personagem.MultiplicadorDano
            : 1f;

        intervaloAtaqueAtual = Mathf.Max(
            cooldownMinimo,
            intervaloAtaque *
            Mathf.Max(0.1f, multiplicadorCooldown) *
            bonusCooldown
        );

        danoAtual = dano * multiplicadorDanoLocal * bonusDano;
    }

    private void Update()
    {
        if (!armaAtiva || Time.timeScale <= 0f)
            return;

        tempoAtaque -= Time.deltaTime;

        if (tempoAtaque <= 0f)
        {
            Atacar();

            tempoAtaque = Mathf.Max(
                0.05f,
                intervaloAtaqueAtual
            );
        }
    }

    private void Atacar()
    {
        if (projetilPrefab == null)
        {
            Debug.LogError(
                "Prefab do projétil não configurado no PlayerAttack."
            );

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

        StartCoroutine(MoverTiro(tiro, alvo, danoAtual));
    }

    private IEnumerator MoverTiro(
        GameObject tiro,
        GameObject alvo,
        float danoDisparo
    )
    {
        while (tiro != null && alvo != null)
        {
            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }

            Vector2 direcao = (
                (Vector2)alvo.transform.position -
                (Vector2)tiro.transform.position
            ).normalized;

            float angulo = Mathf.Atan2(
                direcao.y,
                direcao.x
            ) * Mathf.Rad2Deg;

            tiro.transform.rotation = Quaternion.Euler(
                0f,
                0f,
                angulo + ajusteRotacaoSprite
            );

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
                    damageable =
                        alvo.GetComponentInParent<Damageable>();

                if (damageable != null)
                    damageable.ReceberDano(danoDisparo);

                Destroy(tiro);
                yield break;
            }

            yield return null;
        }

        if (tiro != null)
            Destroy(tiro);
    }
}

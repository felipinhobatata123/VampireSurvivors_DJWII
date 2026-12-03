
using UnityEngine;
using System.Collections.Generic;

public class CajadoTrovao : MonoBehaviour
{
    [Header("Configuração do ataque")]

    [SerializeField] private float intervaloAtaque = 2.5f;
    [SerializeField] private float alcance = 8f;
    [SerializeField] private float dano = 30f;
    [SerializeField] private int raiosPorAtaque = 2;

    [Header("Progressão da arma")]

    [SerializeField, Range(0f, 0.9f)]
    private float reducaoCooldownPorNivelPar = 0.10f;

    [SerializeField, Min(0f)]
    private float aumentoDanoPorNivelImpar = 0.20f;

    [SerializeField, Min(0.01f)]
    private float cooldownMinimo = 0.1f;

    [Header("Efeito visual")]

    [SerializeField] private GameObject prefabEfeitoRaio;

    [Tooltip("Deslocamento visual em relação à posição do inimigo.")]
    [SerializeField] private Vector3 deslocamentoVisual = Vector3.zero;

    [Tooltip("Multiplicador de tamanho do efeito.")]
    [SerializeField, Min(0.01f)]
    private float escalaVisual = 1f;

    [Tooltip("Correção de rotação da imagem original.")]
    [SerializeField] private float ajusteRotacaoSprite = 0f;

    [SerializeField] private string camadaOrdenacao = "Default";
    [SerializeField] private int ordemOrdenacao = 20;

    private bool armaAtiva;
    private int nivel;

    private float tempoProximoAtaque;
    private float intervaloAtaqueAtual;
    private float danoAtual;

    private Personagem personagem;

    public int Nivel => nivel;

    private void Awake()
    {
        personagem = GetComponentInParent<Personagem>();

        if (personagem == null)
            personagem = FindFirstObjectByType<Personagem>();

        if (prefabEfeitoRaio == null)
        {
            Debug.LogError(
                "Prefab do efeito de raio não configurado em CajadoTrovao."
            );
        }

        AtualizarAtributos();
    }

    public void Ativar()
    {
        if (armaAtiva)
            return;

        armaAtiva = true;
        tempoProximoAtaque = 0.1f;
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
            tempoProximoAtaque = Mathf.Min(
                tempoProximoAtaque,
                intervaloAtaqueAtual
            );
        }
    }

    public void AtualizarBonusGlobais()
    {
        AtualizarAtributos();

        if (armaAtiva)
        {
            tempoProximoAtaque = Mathf.Min(
                tempoProximoAtaque,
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

        tempoProximoAtaque -= Time.deltaTime;

        if (tempoProximoAtaque <= 0f)
        {
            Atacar();

            tempoProximoAtaque = Mathf.Max(
                0.1f,
                intervaloAtaqueAtual
            );
        }
    }

    private void Atacar()
    {
        GameObject[] inimigos =
            GameObject.FindGameObjectsWithTag("Enemy");

        List<GameObject> alvos = new List<GameObject>();

        Vector2 centro = transform.position;

        // Encontra os inimigos dentro do alcance.
        foreach (GameObject inimigo in inimigos)
        {
            if (inimigo == null)
                continue;

            float distancia = Vector2.Distance(
                centro,
                inimigo.transform.position
            );

            if (distancia <= alcance)
                alvos.Add(inimigo);
        }

        if (alvos.Count == 0)
            return;

        int quantidade = Mathf.Min(
            Mathf.Max(1, raiosPorAtaque),
            alvos.Count
        );

        // Seleciona alvos aleatórios sem repetir.
        for (int i = 0; i < quantidade; i++)
        {
            int indice = Random.Range(0, alvos.Count);

            GameObject alvo = alvos[indice];
            alvos.RemoveAt(indice);

            if (alvo == null)
                continue;

            Vector3 posicaoAlvo = alvo.transform.position;

            // Aplica o dano.
            Damageable damageable =
                alvo.GetComponent<Damageable>();

            if (damageable == null)
            {
                damageable =
                    alvo.GetComponentInParent<Damageable>();
            }

            if (damageable != null)
                damageable.ReceberDano(danoAtual);

            // Cria o efeito visual na posição do alvo.
            CriarRaio(posicaoAlvo);
        }
    }

    private void CriarRaio(Vector3 posicaoAlvo)
    {
        if (prefabEfeitoRaio == null)
            return;

        Vector3 posicaoVisual =
            posicaoAlvo + deslocamentoVisual;

        Quaternion rotacao = Quaternion.Euler(
            0f,
            0f,
            ajusteRotacaoSprite
        );

        GameObject efeito = Instantiate(
            prefabEfeitoRaio,
            posicaoVisual,
            rotacao
        );

        // Ajusta o tamanho do efeito.
        efeito.transform.localScale *= escalaVisual;

        // Configura a ordem de renderização.
        SpriteRenderer[] renderizadores =
            efeito.GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer renderizador in renderizadores)
        {
            renderizador.sortingLayerName = camadaOrdenacao;
            renderizador.sortingOrder = ordemOrdenacao;
        }
    }
}

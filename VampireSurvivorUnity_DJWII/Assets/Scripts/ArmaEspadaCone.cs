
using UnityEngine;

public class ArmaEspadaCone : MonoBehaviour
{
    [Header("Configuração do ataque")]

    [SerializeField] private float intervaloAtaque = 1f;
    [SerializeField] private float dano = 35f;
    [SerializeField] private float alcance = 3f;

    [Tooltip("Abertura total do cone em graus.")]
    [Range(1f, 360f)]
    [SerializeField] private float aberturaCone = 100f;

    [Header("Progressão da arma")]

    [SerializeField, Range(0f, 0.9f)]
    private float reducaoCooldownPorNivelPar = 0.10f;

    [SerializeField, Min(0f)]
    private float aumentoAlcancePorNivelImpar = 0.20f;

    [SerializeField, Min(0.01f)]
    private float cooldownMinimo = 0.05f;

    [Header("Efeito visual")]

    [SerializeField] private Transform visualEspada;
    [SerializeField] private AnimacaoSprite animacaoEspada;

    [Tooltip("Correção da rotação da imagem original.")]
    [SerializeField] private float ajusteRotacaoSprite = 0f;

    [Tooltip("Distância inicial do efeito em relação ao jogador.")]
    [SerializeField, Min(0f)]
    private float distanciaVisual = 0.75f;

    private bool armaAtiva;
    private int nivel;

    private float tempoProximoAtaque;

    private float intervaloAtaqueAtual;
    private float alcanceAtual;
    private float danoAtual;

    private Vector3 escalaVisualBase;

    private Personagem personagem;

    public int Nivel => nivel;

    private void Awake()
    {
        personagem = GetComponentInParent<Personagem>();

        if (personagem == null)
            personagem = FindFirstObjectByType<Personagem>();

        // Localiza o objeto visual.
        if (visualEspada == null)
            visualEspada = transform.Find("VisualEspada");

        // Localiza o componente de animação.
        if (animacaoEspada == null && visualEspada != null)
        {
            animacaoEspada =
                visualEspada.GetComponent<AnimacaoSprite>();
        }

        // Guarda a escala original do efeito.
        if (visualEspada != null)
        {
            escalaVisualBase = visualEspada.localScale;
        }

        if (visualEspada == null)
        {
            Debug.LogError(
                "VisualEspada não encontrado em " + gameObject.name
            );
        }

        if (animacaoEspada == null)
        {
            Debug.LogError(
                "AnimacaoSprite não encontrado no VisualEspada."
            );
        }

        AtualizarAtributos();
    }

    public void Ativar()
    {
        if (armaAtiva)
            return;

        armaAtiva = true;
        tempoProximoAtaque = 0.05f;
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

        int melhoriasAlcance = Mathf.Max(
            0,
            (nivel - 1) / 2
        );

        float multiplicadorCooldown =
            1f - melhoriasCooldown * reducaoCooldownPorNivelPar;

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

        alcanceAtual = alcance * (
            1f + melhoriasAlcance * aumentoAlcancePorNivelImpar
        );

        danoAtual = dano * bonusDano;

        // Atualiza o tamanho visual conforme o alcance.
        AtualizarEscalaVisual();
    }

    private void AtualizarEscalaVisual()
    {
        if (visualEspada == null || alcance <= 0.001f)
            return;

        float multiplicadorVisual = alcanceAtual / alcance;

        visualEspada.localScale =
            escalaVisualBase * multiplicadorVisual;
    }

    private void Update()
    {
        if (!armaAtiva || Time.timeScale <= 0f)
            return;

        tempoProximoAtaque -= Time.deltaTime;

        if (tempoProximoAtaque <= 0f)
            Atacar();
    }

    private void Atacar()
    {
        GameObject[] inimigos =
            GameObject.FindGameObjectsWithTag("Enemy");

        GameObject alvo = null;
        float menorDistancia = float.MaxValue;

        Vector2 centro = transform.position;

        foreach (GameObject inimigo in inimigos)
        {
            if (inimigo == null)
                continue;

            float distancia = Vector2.Distance(
                centro,
                inimigo.transform.position
            );

            if (distancia <= alcanceAtual &&
                distancia < menorDistancia)
            {
                menorDistancia = distancia;
                alvo = inimigo;
            }
        }

        if (alvo == null)
        {
            tempoProximoAtaque = 0.2f;
            return;
        }

        Vector2 direcao = (
            (Vector2)alvo.transform.position - centro
        ).normalized;

        if (direcao == Vector2.zero)
            direcao = Vector2.right;

        MostrarAtaque(direcao);

        foreach (GameObject inimigo in inimigos)
        {
            if (inimigo == null)
                continue;

            Vector2 direcaoInimigo =
                (Vector2)inimigo.transform.position - centro;

            float distancia = direcaoInimigo.magnitude;

            if (distancia > alcanceAtual)
                continue;

            if (distancia > 0.001f)
            {
                float angulo = Vector2.Angle(
                    direcao,
                    direcaoInimigo
                );

                if (angulo > aberturaCone * 0.5f)
                    continue;
            }

            Damageable damageable =
                inimigo.GetComponent<Damageable>();

            if (damageable == null)
            {
                damageable =
                    inimigo.GetComponentInParent<Damageable>();
            }

            if (damageable != null)
                damageable.ReceberDano(danoAtual);
        }

        tempoProximoAtaque = Mathf.Max(
            0.05f,
            intervaloAtaqueAtual
        );
    }

    private void MostrarAtaque(Vector2 direcao)
    {
        if (visualEspada == null || animacaoEspada == null)
            return;

        float multiplicadorVisual =
            alcanceAtual / Mathf.Max(0.001f, alcance);

        float angulo = Mathf.Atan2(
            direcao.y,
            direcao.x
        ) * Mathf.Rad2Deg;

        visualEspada.position =
            transform.position +
            (Vector3)(
                direcao.normalized *
                distanciaVisual *
                multiplicadorVisual
            );

        visualEspada.rotation = Quaternion.Euler(
            0f,
            0f,
            angulo + ajusteRotacaoSprite
        );
        animacaoEspada.Tocar();
    }
}

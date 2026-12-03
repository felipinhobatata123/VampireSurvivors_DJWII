
using UnityEngine;

[RequireComponent(typeof(Personagem))]
public class AnimacaoPersonagem : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Personagem personagem;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Animação - Frente (baixo)")]
    [SerializeField] private Sprite[] framesFrente;

    [Header("Animação - Costas (cima)")]
    [SerializeField] private Sprite[] framesAtras;

    [Header("Animação - Lateral")]
    [SerializeField] private Sprite[] framesLado;

    [Header("Configuração")]
    [SerializeField, Min(1f)]
    private float quadrosPorSegundo = 10f;

    private Sprite[] animacaoAtual;

    private int quadroAtual;
    private float tempoQuadro;

    private void Awake()
    {
        if (personagem == null)
            personagem = GetComponent<Personagem>();

        if (spriteRenderer == null)
        {
            Debug.LogError(
                "SpriteRenderer não configurado em AnimacaoPersonagem."
            );

            enabled = false;
            return;
        }

        DefinirAnimacao(framesFrente, false);
    }

    private void Update()
    {
        if (personagem == null || spriteRenderer == null)
            return;

        Vector2 direcao = personagem.Direcao;

        // Verifica se o personagem está parado.
        if (direcao.sqrMagnitude < 0.001f)
        {
            PararAnimacao();
            return;
        }

        // Movimento horizontal.
        if (Mathf.Abs(direcao.x) > Mathf.Abs(direcao.y))
        {
            bool inverter = direcao.x < 0f;

            DefinirAnimacao(framesLado, inverter);
        }
        // Movimento vertical para cima.
        else if (direcao.y > 0f)
        {
            DefinirAnimacao(framesAtras, false);
        }
        // Movimento vertical para baixo.
        else
        {
            DefinirAnimacao(framesFrente, false);
        }

        AtualizarQuadros();
    }

    private void DefinirAnimacao(Sprite[] novaAnimacao, bool inverter)
    {
        if (novaAnimacao == null || novaAnimacao.Length == 0)
            return;

        // Evita reiniciar a animação a cada frame.
        if (animacaoAtual == novaAnimacao &&
            spriteRenderer.flipX == inverter)
            return;

        animacaoAtual = novaAnimacao;

        spriteRenderer.flipX = inverter;

        quadroAtual = 0;
        tempoQuadro = 0f;

        spriteRenderer.sprite = animacaoAtual[0];
    }

    private void AtualizarQuadros()
    {
        if (animacaoAtual == null || animacaoAtual.Length == 0)
            return;

        if (Time.timeScale <= 0f)
            return;

        tempoQuadro += Time.deltaTime;

        float duracaoQuadro = 1f / quadrosPorSegundo;

        while (tempoQuadro >= duracaoQuadro)
        {
            tempoQuadro -= duracaoQuadro;

            quadroAtual++;

            if (quadroAtual >= animacaoAtual.Length)
                quadroAtual = 0;

            spriteRenderer.sprite = animacaoAtual[quadroAtual];
        }
    }

    private void PararAnimacao()
    {
        tempoQuadro = 0f;
        quadroAtual = 0;

        if (animacaoAtual != null && animacaoAtual.Length > 0)
            spriteRenderer.sprite = animacaoAtual[0];
    }
}

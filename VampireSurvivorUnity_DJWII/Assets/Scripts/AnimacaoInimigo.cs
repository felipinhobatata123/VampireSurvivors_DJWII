
using UnityEngine;

public class AnimacaoInimigo : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Sprites da animação")]
    [SerializeField] private Sprite[] quadros;

    [Header("Configuração")]
    [SerializeField, Min(1f)]
    private float quadrosPorSegundo = 10f;

    [SerializeField, Min(0.0001f)]
    private float movimentoMinimo = 0.0001f;

    private Vector3 posicaoAnterior;

    private int quadroAtual;
    private float tempoAcumulado;

    private bool estavaMovendo;

    private void Awake()
    {
        // Procura o SpriteRenderer no próprio objeto ou nos filhos.
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        }

        if (spriteRenderer == null)
        {
            Debug.LogError(
                "SpriteRenderer não encontrado em " + gameObject.name
            );

            enabled = false;
            return;
        }

        if (quadros == null || quadros.Length == 0)
        {
            Debug.LogError(
                "Nenhum sprite configurado em " + gameObject.name
            );

            enabled = false;
            return;
        }

        posicaoAnterior = transform.position;

        spriteRenderer.sprite = quadros[0];
    }

    private void LateUpdate()
    {
        Vector3 deslocamento =
            transform.position - posicaoAnterior;

        posicaoAnterior = transform.position;

        if (Time.timeScale <= 0f)
            return;

        bool estaMovendo =
            deslocamento.sqrMagnitude >
            movimentoMinimo * movimentoMinimo;

        if (!estaMovendo)
        {
            PararAnimacao();
            return;
        }

        // Espelha apenas quando existe movimento horizontal.
        if (deslocamento.x > movimentoMinimo)
        {
            spriteRenderer.flipX = false;
        }
        else if (deslocamento.x < -movimentoMinimo)
        {
            spriteRenderer.flipX = true;
        }

        // Inicia a animação quando o inimigo começa a andar.
        if (!estavaMovendo)
        {
            quadroAtual = 0;
            tempoAcumulado = 0f;
            spriteRenderer.sprite = quadros[0];
        }

        estavaMovendo = true;

        AtualizarAnimacao();
    }

    private void AtualizarAnimacao()
    {
        if (quadros.Length <= 1)
            return;

        tempoAcumulado += Time.deltaTime;

        float duracaoQuadro =
            1f / Mathf.Max(1f, quadrosPorSegundo);

        while (tempoAcumulado >= duracaoQuadro)
        {
            tempoAcumulado -= duracaoQuadro;

            quadroAtual++;

            if (quadroAtual >= quadros.Length)
                quadroAtual = 0;

            spriteRenderer.sprite = quadros[quadroAtual];
        }
    }

    private void PararAnimacao()
    {
        if (!estavaMovendo)
            return;

        estavaMovendo = false;

        quadroAtual = 0;
        tempoAcumulado = 0f;

        spriteRenderer.sprite = quadros[0];
    }
}

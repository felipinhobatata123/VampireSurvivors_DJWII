
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AnimacaoSprite : MonoBehaviour
{
    [Header("Sprites da animação")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] quadros;

    [Header("Configuração")]
    [SerializeField, Min(0.1f)]
    private float quadrosPorSegundo = 12f;

    [SerializeField] private bool repetir = true;
    [SerializeField] private bool tocarAoIniciar = true;

    [Header("Ao terminar")]
    [SerializeField] private bool desativarRendererAoTerminar;
    [SerializeField] private bool destruirObjetoAoTerminar;

    private int indiceAtual;
    private float tempoAcumulado;
    private bool tocando;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (quadros == null || quadros.Length == 0)
        {
            Debug.LogWarning(
                "Nenhum quadro configurado em " + gameObject.name
            );

            enabled = false;
            return;
        }

        if (tocarAoIniciar)
        {
            IniciarAnimacao();
        }
        else
        {
            spriteRenderer.enabled = false;
        }
    }

    private void Update()
    {
        if (!tocando || Time.timeScale <= 0f)
            return;

        tempoAcumulado += Time.deltaTime;

        float duracaoQuadro =
            1f / Mathf.Max(0.1f, quadrosPorSegundo);

        while (tempoAcumulado >= duracaoQuadro)
        {
            tempoAcumulado -= duracaoQuadro;
            indiceAtual++;

            if (indiceAtual >= quadros.Length)
            {
                if (repetir)
                {
                    indiceAtual = 0;
                }
                else
                {
                    indiceAtual = quadros.Length - 1;
                    spriteRenderer.sprite = quadros[indiceAtual];

                    Finalizar();
                    return;
                }
            }

            spriteRenderer.sprite = quadros[indiceAtual];
        }
    }

    public void Tocar()
    {
        if (quadros == null || quadros.Length == 0)
            return;

        IniciarAnimacao();
    }

    public void Parar()
    {
        tocando = false;

        if (desativarRendererAoTerminar)
            spriteRenderer.enabled = false;
    }

    private void IniciarAnimacao()
    {
        indiceAtual = 0;
        tempoAcumulado = 0f;
        tocando = true;

        spriteRenderer.sprite = quadros[0];
        spriteRenderer.enabled = true;
    }

    private void Finalizar()
    {
        tocando = false;

        if (destruirObjetoAoTerminar)
        {
            Destroy(gameObject);
            return;
        }

        if (desativarRendererAoTerminar)
            spriteRenderer.enabled = false;
    }
}


using UnityEngine;
using System.Collections;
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

    [SerializeField] private float alturaRaio = 3.5f;
    [SerializeField] private float dispersaoRaio = 0.55f;
    [SerializeField] private float duracaoVisual = 0.18f;
    [SerializeField] private float larguraRaio = 0.14f;

    [SerializeField] private Color corRaio =
        new Color(0.65f, 0.85f, 1f, 1f);

    [SerializeField] private Material materialRaio;
    [SerializeField] private string camadaOrdenacao = "Default";
    [SerializeField] private int ordemOrdenacao = 20;

    private bool armaAtiva;
    private int nivel;

    private float tempoProximoAtaque;
    private float intervaloAtaqueAtual;
    private float danoAtual;

    private Material materialInstancia;

    private Personagem personagem;

    public int Nivel => nivel;

    private void Awake()
    {
        personagem = GetComponentInParent<Personagem>();

        if (personagem == null)
            personagem = FindFirstObjectByType<Personagem>();

        AtualizarAtributos();
        CriarMaterial();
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

        for (int i = 0; i < quantidade; i++)
        {
            int indice = Random.Range(0, alvos.Count);

            GameObject alvo = alvos[indice];
            alvos.RemoveAt(indice);

            if (alvo == null)
                continue;

            Vector3 posicaoAlvo = alvo.transform.position;

            Damageable damageable =
                alvo.GetComponent<Damageable>();

            if (damageable == null)
                damageable =
                    alvo.GetComponentInParent<Damageable>();

            if (damageable != null)
                damageable.ReceberDano(danoAtual);

            CriarRaio(posicaoAlvo);
        }
    }

    private void CriarMaterial()
    {
        if (materialRaio != null)
        {
            materialInstancia = new Material(materialRaio);
        }
        else
        {
            Shader shader = Shader.Find("Sprites/Default");

            if (shader != null)
                materialInstancia = new Material(shader);
        }

        if (materialInstancia != null)
            materialInstancia.color = corRaio;
    }

    private void CriarRaio(Vector3 posicaoAlvo)
    {
        GameObject objetoRaio =
            new GameObject("Efeito Relampago");

        LineRenderer linha =
            objetoRaio.AddComponent<LineRenderer>();

        linha.useWorldSpace = true;
        linha.positionCount = 7;

        linha.startWidth = larguraRaio;
        linha.endWidth = larguraRaio * 0.45f;

        linha.numCapVertices = 2;
        linha.numCornerVertices = 2;

        linha.alignment = LineAlignment.View;

        linha.sortingLayerName = camadaOrdenacao;
        linha.sortingOrder = ordemOrdenacao;

        linha.startColor = corRaio;
        linha.endColor = corRaio;

        if (materialInstancia != null)
            linha.sharedMaterial = materialInstancia;

        float posicaoZ = posicaoAlvo.z - 0.2f;

        Vector3 inicio = new Vector3(
            posicaoAlvo.x,
            posicaoAlvo.y + alturaRaio,
            posicaoZ
        );

        Vector3 fim = new Vector3(
            posicaoAlvo.x,
            posicaoAlvo.y,
            posicaoZ
        );

        for (int i = 0; i < linha.positionCount; i++)
        {
            float porcentagem =
                (float)i / (linha.positionCount - 1);

            Vector3 ponto = Vector3.Lerp(
                inicio,
                fim,
                porcentagem
            );

            if (i > 0 && i < linha.positionCount - 1)
            {
                ponto.x += Random.Range(
                    -dispersaoRaio,
                    dispersaoRaio
                );

                ponto.y += Random.Range(
                    -dispersaoRaio * 0.25f,
                    dispersaoRaio * 0.25f
                );
            }

            linha.SetPosition(i, ponto);
        }

        StartCoroutine(DestruirRaio(objetoRaio));
    }

    private IEnumerator DestruirRaio(GameObject raio)
    {
        yield return new WaitForSeconds(
            Mathf.Max(0.01f, duracaoVisual)
        );

        if (raio != null)
            Destroy(raio);
    }

    private void OnDestroy()
    {
        if (materialInstancia != null)
            Destroy(materialInstancia);
    }
}

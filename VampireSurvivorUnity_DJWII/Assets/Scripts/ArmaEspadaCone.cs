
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

    [SerializeField] private float duracaoVisual = 0.15f;

    [SerializeField] private Color corVisual =
        new Color(0.3f, 0.8f, 1f, 0.35f);

    [SerializeField] private Material materialCone;
    [SerializeField] private string camadaOrdenacao = "Default";
    [SerializeField] private int ordemOrdenacao = 10;

    private bool armaAtiva;
    private int nivel;

    private float tempoProximoAtaque;
    private float tempoVisual;

    private float intervaloAtaqueAtual;
    private float alcanceAtual;
    private float danoAtual;

    private Transform visualCone;
    private MeshRenderer visualRenderer;
    private Mesh meshVisual;
    private Material materialInstancia;

    private Personagem personagem;

    public int Nivel => nivel;

    private void Awake()
    {
        personagem = GetComponentInParent<Personagem>();

        if (personagem == null)
            personagem = FindFirstObjectByType<Personagem>();

        AtualizarAtributos();
        CriarVisual();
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

        AtualizarMeshVisual();
    }

    private void Update()
    {
        if (!armaAtiva || Time.timeScale <= 0f)
            return;

        AtualizarVisual();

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

        MostrarCone(direcao);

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
                damageable =
                    inimigo.GetComponentInParent<Damageable>();

            if (damageable != null)
                damageable.ReceberDano(danoAtual);
        }

        tempoProximoAtaque = Mathf.Max(
            0.05f,
            intervaloAtaqueAtual
        );
    }

    private void MostrarCone(Vector2 direcao)
    {
        if (visualCone == null || visualRenderer == null)
            return;

        float angulo = Mathf.Atan2(
            direcao.y,
            direcao.x
        ) * Mathf.Rad2Deg;

        visualCone.rotation = Quaternion.Euler(
            0f,
            0f,
            angulo
        );

        visualRenderer.enabled = true;
        tempoVisual = duracaoVisual;
    }

    private void AtualizarVisual()
    {
        if (tempoVisual <= 0f)
            return;

        tempoVisual -= Time.deltaTime;

        if (tempoVisual <= 0f && visualRenderer != null)
            visualRenderer.enabled = false;
    }

    private void CriarVisual()
    {
        GameObject objetoVisual =
            new GameObject("Visual Espada Cone");

        visualCone = objetoVisual.transform;
        visualCone.SetParent(transform, false);
        visualCone.localPosition = Vector3.zero;

        MeshFilter filtro =
            objetoVisual.AddComponent<MeshFilter>();

        visualRenderer =
            objetoVisual.AddComponent<MeshRenderer>();

        int segmentos = 32;

        Vector3[] vertices = new Vector3[segmentos + 2];
        int[] triangulos = new int[segmentos * 3];

        vertices[0] = Vector3.zero;

        float alcanceVisual = Mathf.Max(0.1f, alcanceAtual);

        for (int i = 0; i <= segmentos; i++)
        {
            float porcentagem = (float)i / segmentos;

            float angulo = Mathf.Lerp(
                -aberturaCone * 0.5f,
                aberturaCone * 0.5f,
                porcentagem
            ) * Mathf.Deg2Rad;

            vertices[i + 1] = new Vector3(
                Mathf.Cos(angulo) * alcanceVisual,
                Mathf.Sin(angulo) * alcanceVisual,
                0f
            );
        }

        for (int i = 0; i < segmentos; i++)
        {
            int indice = i * 3;

            triangulos[indice] = 0;
            triangulos[indice + 1] = i + 1;
            triangulos[indice + 2] = i + 2;
        }

        meshVisual = new Mesh();
        meshVisual.name = "Mesh Espada Cone";
        meshVisual.vertices = vertices;
        meshVisual.triangles = triangulos;
        meshVisual.RecalculateBounds();

        filtro.mesh = meshVisual;

        if (materialCone != null)
        {
            materialInstancia = new Material(materialCone);
        }
        else
        {
            Shader shader = Shader.Find("Sprites/Default");

            if (shader != null)
                materialInstancia = new Material(shader);
        }

        if (materialInstancia != null)
        {
            materialInstancia.color = corVisual;
            visualRenderer.sharedMaterial = materialInstancia;
        }

        visualRenderer.sortingLayerName = camadaOrdenacao;
        visualRenderer.sortingOrder = ordemOrdenacao;
        visualRenderer.enabled = false;
    }

    private void AtualizarMeshVisual()
    {
        if (meshVisual == null)
            return;

        Vector3[] vertices = meshVisual.vertices;

        int segmentos = vertices.Length - 2;

        float alcanceVisual = Mathf.Max(0.1f, alcanceAtual);

        for (int i = 0; i <= segmentos; i++)
        {
            float porcentagem = (float)i / segmentos;

            float angulo = Mathf.Lerp(
                -aberturaCone * 0.5f,
                aberturaCone * 0.5f,
                porcentagem
            ) * Mathf.Deg2Rad;

            vertices[i + 1] = new Vector3(
                Mathf.Cos(angulo) * alcanceVisual,
                Mathf.Sin(angulo) * alcanceVisual,
                0f
            );
        }

        meshVisual.vertices = vertices;
        meshVisual.RecalculateBounds();
    }

    private void OnDestroy()
    {
        if (meshVisual != null)
            Destroy(meshVisual);

        if (materialInstancia != null)
            Destroy(materialInstancia);
    }
}

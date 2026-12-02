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

    [Header("Efeito visual")]

    [SerializeField] private float duracaoVisual = 0.15f;
    [SerializeField] private Color corVisual =
        new Color(0.3f, 0.8f, 1f, 0.35f);

    [SerializeField] private Material materialCone;
    [SerializeField] private string camadaOrdenacao = "Default";
    [SerializeField] private int ordemOrdenacao = 10;

    private bool armaAtiva;

    private float tempoProximoAtaque;
    private float tempoVisual;

    private Transform visualCone;
    private MeshRenderer visualRenderer;
    private Mesh meshVisual;
    private Material materialInstancia;

    private void Awake()
    {
        CriarVisual();
    }

    public void Ativar()
    {
        if (armaAtiva)
            return;

        armaAtiva = true;
        tempoProximoAtaque = 0.05f;
    }

    private void Update()
    {
        if (!armaAtiva || Time.timeScale <= 0f)
        return;

        AtualizarVisual();

        tempoProximoAtaque -= Time.deltaTime;

        if (tempoProximoAtaque <= 0f)
        {
            Atacar();
        }
    }

    private void Atacar()
    {
        GameObject[] inimigos =
            GameObject.FindGameObjectsWithTag("Enemy");

        GameObject alvo = null;
        float menorDistancia = float.MaxValue;

        Vector2 centro = transform.position;

        // Procura o inimigo mais próximo dentro do alcance.
        foreach (GameObject inimigo in inimigos)
        {
            if (inimigo == null)
                continue;

            float distancia = Vector2.Distance(
                centro,
                inimigo.transform.position
            );

            if (distancia <= alcance && distancia < menorDistancia)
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

        // Define para onde o cone vai apontar.
        Vector2 direcao = (
            (Vector2)alvo.transform.position - centro
        ).normalized;

        if (direcao == Vector2.zero)
            direcao = Vector2.right;

        MostrarCone(direcao);

        // Atinge todos os inimigos dentro do cone.
        foreach (GameObject inimigo in inimigos)
        {
            if (inimigo == null)
                continue;

            Vector2 direcaoInimigo =
                (Vector2)inimigo.transform.position - centro;

            float distancia = direcaoInimigo.magnitude;

            if (distancia > alcance)
                continue;

            // Um inimigo exatamente no centro também recebe dano.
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
                damageable = inimigo.GetComponentInParent<Damageable>();

            if (damageable != null)
            {
                damageable.ReceberDano(dano);
            }
        }

        tempoProximoAtaque = Mathf.Max(0.05f, intervaloAtaque);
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
        {
            visualRenderer.enabled = false;
        }
    }

    private void CriarVisual()
    {
        GameObject objetoVisual = new GameObject("Visual Espada Cone");

        visualCone = objetoVisual.transform;
        visualCone.SetParent(transform, false);
        visualCone.localPosition = Vector3.zero;

        MeshFilter filtro = objetoVisual.AddComponent<MeshFilter>();

        visualRenderer = objetoVisual.AddComponent<MeshRenderer>();

        // Cria o formato de um cone em forma de setor circular.
        int segmentos = 32;

        Vector3[] vertices = new Vector3[segmentos + 2];
        int[] triangulos = new int[segmentos * 3];

        vertices[0] = Vector3.zero;

        float alcanceVisual = Mathf.Max(0.1f, alcance);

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

        // Cria um material padrão caso nenhum seja atribuído.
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

    private void OnDestroy()
    {
        if (meshVisual != null)
            Destroy(meshVisual);

        if (materialInstancia != null)
            Destroy(materialInstancia);
    }
}
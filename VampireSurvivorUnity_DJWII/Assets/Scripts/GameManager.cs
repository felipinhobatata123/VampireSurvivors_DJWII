using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Prefabs dos Inimigos")]

    [SerializeField] private GameObject inimigoPrefab;
    [SerializeField] private GameObject inimigoMedioPrefab;
    [SerializeField] private GameObject inimigoFortePrefab;

    [Header("Prob. de Spawn")]

    [SerializeField] private float chanceComum = 70f;
    [SerializeField] private float chanceMedio = 25f;
    [SerializeField] private float chanceForte = 5f;

    [Header("Configuração do Jogador")]

    [SerializeField] private Transform player;
    [SerializeField] private float distanciaSpawn = 10f;

    [Header("Progressão do Spawn")]

    [SerializeField] private float intervaloSpawnInicial = 10f;
    [SerializeField] private float intervaloSpawnMinimo = 1f;
    [SerializeField] private float tempoParaAtingirIntervaloMinimo = 300f;

    private float tempoDecorrido;
    private float tempoDesdeUltimoSpawn;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void Update()
    {
        if (player == null || Time.timeScale <= 0f)
            return;

        tempoDecorrido += Time.deltaTime;
        tempoDesdeUltimoSpawn += Time.deltaTime;

        float progresso = Mathf.Clamp01(
            tempoDecorrido / Mathf.Max(0.01f, tempoParaAtingirIntervaloMinimo)
        );

        float intervaloAtual = Mathf.Lerp(
            intervaloSpawnInicial,
            intervaloSpawnMinimo,
            progresso
        );

        if (tempoDesdeUltimoSpawn >= intervaloAtual)
        {
            SpawnInimigo();
            tempoDesdeUltimoSpawn = 0f;
        }
    }

    private void SpawnInimigo()
    {
        if (player == null)
            return;

        GameObject prefabEscolhido = EscolherInimigo();

        if (prefabEscolhido == null)
            return;

        Vector2 direcao = Random.insideUnitCircle.normalized;

        if (direcao == Vector2.zero)
        {
            direcao = Vector2.right;
        }

        Vector2 posicaoSpawn =
            (Vector2)player.position + direcao * distanciaSpawn;

        Instantiate(
            prefabEscolhido,
            posicaoSpawn,
            Quaternion.identity
        );
    }

    private GameObject EscolherInimigo()
    {
        float pesoTotal = 0f;

        if (inimigoPrefab != null)
            pesoTotal += chanceComum;

        if (inimigoMedioPrefab != null)
            pesoTotal += chanceMedio;

        if (inimigoFortePrefab != null)
            pesoTotal += chanceForte;

        if (pesoTotal <= 0f)
            return null;

        float sorteio = Random.Range(0f, pesoTotal);

        if (inimigoPrefab != null)
        {
            sorteio -= chanceComum;

            if (sorteio < 0f)
            {
                return inimigoPrefab;
            }
        }

        if (inimigoMedioPrefab != null)
        {
            sorteio -= chanceMedio;

            if (sorteio < 0f)
            {
                return inimigoMedioPrefab;
            }
        }

        if (inimigoFortePrefab != null)
            return inimigoFortePrefab;

        return null;
    }

    public void PlayerMorreu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
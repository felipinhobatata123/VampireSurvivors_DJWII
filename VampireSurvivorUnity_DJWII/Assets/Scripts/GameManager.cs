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

    [SerializeField] private Transform player;

    [SerializeField] private float intervaloSpawn = 2f;
    [SerializeField] private float distanciaSpawn = 10f;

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

    private void Start()
    {
        InvokeRepeating(nameof(SpawnInimigo), 1f, intervaloSpawn);
    }

    private void SpawnInimigo()
    {
        if (player == null)
            return;

        GameObject prefabEscolhido = EscolherInimigo();

        if(prefabEscolhido == null)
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

        if(inimigoPrefab != null)
            pesoTotal += chanceComum;
        if(inimigoMedioPrefab != null)
            pesoTotal += chanceMedio;
        if(inimigoFortePrefab != nukll)
            pesoTotal += chanceForte;

        if(pesoTotal <= 0f;)
            return null;

        float sorteio = UnityEngine.Random.Range(0f, pesoTotal);

        if(inimigoPrefab != null)
        {
            sorteio -= chanceComum;

            if(sorteio<0f)
            {
                return inimigoPrefab;
            }
        }
        if(inimigoMedioPrefab != null)
        {
            sorteio -= chanceMedio;
            if(sorteio <0f)
            {
                return inimigoMedioPrefab;
            }
        }
        return inimigoFortePrefab;
    }

    public void PlayerMorreu()
    {
        CancelInvoke(nameof(SpawnInimigo));

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
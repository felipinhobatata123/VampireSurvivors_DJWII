using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject inimigoPrefab;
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
        if (player == null || inimigoPrefab == null)
            return;

        Vector2 direcao = Random.insideUnitCircle.normalized;

        if (direcao == Vector2.zero)
        {
            direcao = Vector2.right;
        }

        Vector2 posicaoSpawn =
            (Vector2)player.position + direcao * distanciaSpawn;

        Instantiate(
            inimigoPrefab,
            posicaoSpawn,
            Quaternion.identity
        );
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
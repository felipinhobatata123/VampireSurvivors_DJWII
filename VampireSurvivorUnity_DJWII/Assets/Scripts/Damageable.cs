using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private float vidaMaxima = 100f;

    [Header("Itens derrubados")]
    [SerializeField] private GameObject orbePrefab;
    [SerializeField] private GameObject bauPrefab;

    private float vidaAtual;

    private Personagem player;
    private bool morreu;

    public int ExperienceGain = 0;

    private void Awake()
    {
        vidaAtual = vidaMaxima;

        player = GetComponent<Personagem>();

        if (player == null)
            EncontrarJogador();
    }

    private void EncontrarJogador()
    {
        GameObject jogador = GameObject.FindGameObjectWithTag("Player");

        if (jogador != null)
            player = jogador.GetComponent<Personagem>();
    }

    public void ReceberDano(float dano)
    {
        if (morreu || dano <= 0f)
            return;

        vidaAtual -= dano;

        if (vidaAtual <= 0f)
        {
            vidaAtual = 0f;
            morreu = true;

            Morrer();
        }
    }

    private void Morrer()
    {
        // Morte do jogador.
        if (CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerMorreu();
            }

            return;
        }

        GameObject prefabOrbe = orbePrefab != null
            ? orbePrefab
            : GameObject.Find("Orbe");

        GameObject prefabBau = bauPrefab != null
            ? bauPrefab
            : GameObject.Find("Bau");

        if (prefabOrbe != null)
        {
            Instantiate(
                prefabOrbe,
                transform.position,
                transform.rotation
            );
        }

        int numero = Random.Range(1, 20);

        if (numero > 15 && prefabBau != null)
        {
            Instantiate(
                prefabBau,
                transform.position,
                transform.rotation
            );
        }

        if (player == null)
            EncontrarJogador();

        if (player != null)
        {
            player.GanharXP(ExperienceGain);
        }

        Destroy(gameObject);
    }
}
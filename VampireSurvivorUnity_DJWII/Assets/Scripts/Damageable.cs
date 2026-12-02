using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private float vidaMaxima = 100f;
    public float VidaAtual => vidaAtual;
    public float VidaMaxima => vidaMaxima;

    [Header("Experiência")]

    [SerializeField] private GameObject orbePrefab;

    [Min(0)]
    public int ExperienceGain = 25;

    private float vidaAtual;
    private bool morreu;

    private void Awake()
    {
        vidaAtual = vidaMaxima;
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
                GameManager.Instance.PlayerMorreu();

            return;
        }

        // Cria o orbe de experiência.
        if (orbePrefab != null)
        {
            GameObject instanciaOrbe = Instantiate(
                orbePrefab,
                transform.position,
                transform.rotation
            );

            Orbe orbe = instanciaOrbe.GetComponent<Orbe>();

            if (orbe != null)
            {
                orbe.ConfigurarXP(ExperienceGain);
            }
            else
            {
                Debug.LogError("O prefab do orbe não possui o script Orbe.");
            }
        }
        else
        {
            Debug.LogWarning("Prefab do orbe não configurado em " + gameObject.name);
        }

        Destroy(gameObject);
    }
}
using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private float vidaMaxima = 100f;

    private float vidaAtual;
    public int ExperienceGain = 0;
    Personagem Player;

    private void Awake()
    {
        vidaAtual = vidaMaxima;
        Player = this.GetComponent<Personagem>();
    }

    public void ReceberDano(float dano)
    {
        vidaAtual -= dano;

        if (vidaAtual <= 0)
        {
            vidaAtual = 0;
            Morrer();
        }
    }

    private void Morrer()
    {
        if (CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerMorreu();
            }
        }
        else
        {
            Destroy(gameObject);
            Player.GanharXP(ExperienceGain);
        }
    }
}
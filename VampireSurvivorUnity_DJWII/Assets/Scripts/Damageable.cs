using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private float vidaMaxima = 100f;

    private float vidaAtual;
    public int ExperienceGain = 0;
    Personagem Player;

    private float numero;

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
            numero = Random.Range(1,10);
            Debug.Log(numero);
            if(numero > 1)
            {
                Instantiate(GameObject.Find("Bau"), this.transform.position, this.transform.rotation);
                Destroy(gameObject);
                Player.GanharXP(ExperienceGain);
            }
            Destroy(gameObject);
            Player.GanharXP(ExperienceGain);
            
        }
    }

    void Update()
    {
        Debug.Log(vidaAtual);
    }
}
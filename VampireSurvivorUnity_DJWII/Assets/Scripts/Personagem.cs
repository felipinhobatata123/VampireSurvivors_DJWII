using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Personagem : MonoBehaviour
{
    [SerializeField] private float velocidade = 5f;
    [SerializeField] private GameObject Item;

    [SerializeField]private Text texto;

    public float Dinheiro;

    public Vector2 Direcao;

    private Rigidbody2D rb;
    public int Experience = 0;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        rb.linearVelocity = Direcao * velocidade;
        texto.text = $"Dinheiro Atual: {Dinheiro}";
        //Debug.Log(Dinheiro);
        //Debug.Log(Experience);
    }

    public void Andar(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Direcao = context.ReadValue<Vector2>().normalized;
        }
        else if (context.canceled)
        {
            Direcao = Vector2.zero;
        }
    }
    public void GanharXP(int ExperienceGain)
    {
        Experience += ExperienceGain;
    }

    public void GanharDinheiro(float Dinheiro)
    {
        this.Dinheiro = this.Dinheiro + Dinheiro;
    }

    public void ReceberItem(GameObject Item)
    {
        this.Item = Item;
    }
}
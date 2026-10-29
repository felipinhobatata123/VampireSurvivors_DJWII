using UnityEngine;
using UnityEngine.InputSystem;

public class Personagem : MonoBehaviour
{
    [SerializeField] private float velocidade = 5f;
    [SerializeField] private GameObject Item;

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

    public void ReceberItem(GameObject Item)
    {
        this.Item = Item;
    }
}
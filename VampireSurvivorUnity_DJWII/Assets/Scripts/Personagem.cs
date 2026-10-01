using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class Personagem : MonoBehaviour
{
    [SerializeField]private float velocidade;
    [SerializeField]private GameObject AtaqueDoPersonagem;

    public Vector2 Direcao;
    [SerializeField]private int PontosDeVida;

    [SerializeField]private Transform PontoDeSaida;

    private bool PodeAtacar = true;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(velocidade * Direcao.x, velocidade * Direcao.y);
    }

    public void Andar(InputAction.CallbackContext context)
    {
        //Direcao = new Vector2(context.ReadValue<Vector2>().x, context.ReadValue<Vector2>().y);
        
        if(context.performed)
        {
            Direcao = new Vector2(context.ReadValue<Vector2>().x, context.ReadValue<Vector2>().y).normalized;
            //rb.linearVelocity = new Vector2(velocidade * Direcao.x, velocidade * Direcao.y);
        }
        else
        {
            Direcao = new Vector2(0, 0);
        }
        //rb.linearVelocity = new Vector2(velocidade * Direcao.x, velocidade * Direcao.y);
    }

    public void Ataque(InputAction.CallbackContext context)
    {
        if(context.performed && PodeAtacar == true)
        {
            PodeAtacar = false;
            StartCoroutine(Atacar());
        }
    }

    IEnumerator Atacar()
    {
        Instantiate(AtaqueDoPersonagem, PontoDeSaida.position, AtaqueDoPersonagem.transform.rotation);
        
        yield return new WaitForSeconds(1f);

        PodeAtacar = true;
    }

    public void ReceberDano(int dano)
    {
        PontosDeVida = PontosDeVida - dano;
    }
}

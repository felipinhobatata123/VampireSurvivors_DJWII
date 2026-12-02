using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Personagem : MonoBehaviour
{
    [Header("Movimentação")]

    [SerializeField] private float velocidade = 5f;

    [Header("Interface")]

    [SerializeField] private TMP_Text texto;
    [SerializeField] private TMP_Text textoXP;
    [SerializeField] private TMP_Text textoNivel;
    [SerializeField] private TMP_Text textoVida;

    [Header("Progressão")]

    [SerializeField] private int xpInicialProximoNivel = 100;
    [SerializeField] private int aumentoXPPorNivel = 50;

    [SerializeField] private LevelUpUI levelUpUI;

    public float Dinheiro;
    public Vector2 Direcao;

    public int Experience = 0;

    public int Nivel { get; private set; } = 1;

    public int XPParaProximoNivel { get; private set; }

    private Rigidbody2D rb;
    private Damageable damageable;

    private void Awake()
    {
        XPParaProximoNivel = Mathf.Max(1, xpInicialProximoNivel);

        if (levelUpUI == null)
            levelUpUI = FindFirstObjectByType<LevelUpUI>();

        damageable = GetComponent<Damageable>();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (damageable == null)
            Debug.LogError("Damageable não encontrado no jogador.");

        AtualizarHUD();

        if (levelUpUI != null)
        {
            levelUpUI.IniciarEscolhaInicial();
        }
        else
        {
            Debug.LogError("LevelUpUI não encontrado na cena.");
        }
    }

    private void Update()
    {
        if (rb != null)
        {
            if (Time.timeScale > 0f)
                rb.linearVelocity = Direcao * velocidade;
            else
                rb.linearVelocity = Vector2.zero;
        }

        AtualizarHUD();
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

    public void GanharXP(int quantidade)
    {
        if (quantidade <= 0)
            return;

        Experience += quantidade;

        while (Experience >= XPParaProximoNivel)
        {
            Experience -= XPParaProximoNivel;

            Nivel++;

            XPParaProximoNivel += Mathf.Max(
                0,
                aumentoXPPorNivel
            );

            if (levelUpUI == null)
                levelUpUI = FindFirstObjectByType<LevelUpUI>();

            if (levelUpUI != null)
            {
                levelUpUI.SolicitarEscolha();
            }
            else
            {
                Debug.LogError("LevelUpUI não encontrado na cena.");
            }
        }

        AtualizarHUD();
    }

    public void GanharDinheiro(float quantidade)
    {
        Dinheiro += quantidade;
    }

    private void AtualizarHUD()
    {
        if (texto != null)
            texto.text = $"Dinheiro Atual: {Dinheiro}";

        if (textoXP != null)
            textoXP.text = $"XP: {Experience}/{XPParaProximoNivel}";

        if (textoNivel != null)
            textoNivel.text = $"Nível: {Nivel}";

        if (textoVida != null && damageable != null)
        {
            textoVida.text =
                $"Vida: {damageable.VidaAtual:0}/{damageable.VidaMaxima:0}";
        }
    }
}
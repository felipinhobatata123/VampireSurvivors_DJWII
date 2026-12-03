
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

    [Header("Itens Globais")]
    [SerializeField, Range(0f, 0.9f)]
    private float reducaoCooldownPorLuva = 0.10f;

    [SerializeField, Min(0f)]
    private float aumentoVidaPorCapacete = 20f;

    [SerializeField, Min(0f)]
    private float aumentoDanoPorLivro = 0.20f;

    public float Dinheiro;
    public Vector2 Direcao;
    public int Experience = 0;

    public int Nivel { get; private set; } = 1;
    public int XPParaProximoNivel { get; private set; }

    public int NivelLuva { get; private set; }
    public int NivelCapacete { get; private set; }
    public int NivelLivro { get; private set; }

    public float MultiplicadorCooldown =>
        Mathf.Max(0.1f, 1f - NivelLuva * reducaoCooldownPorLuva);

    public float MultiplicadorDano =>
        1f + NivelLivro * aumentoDanoPorLivro;

    private Rigidbody2D rb;
    private Damageable damageable;
    private SistemaArmas sistemaArmas;

    private void Awake()
    {
        XPParaProximoNivel = Mathf.Max(1, xpInicialProximoNivel);

        damageable = GetComponent<Damageable>();

        if (levelUpUI == null)
            levelUpUI = FindFirstObjectByType<LevelUpUI>();

        sistemaArmas = GetComponentInChildren<SistemaArmas>(true);
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (damageable == null)
            Debug.LogError("Damageable não encontrado no jogador.");

        if (sistemaArmas == null)
        {
            Debug.LogError("SistemaArmas não encontrado no jogador.");
        }
        else if (SelecaoArmaInicial.PossuiEscolha)
        {
            sistemaArmas.Equipar(
                SelecaoArmaInicial.ArmaEscolhida
            );

            Debug.Log(
                "Arma inicial equipada: " +
                SelecaoArmaInicial.ArmaEscolhida
            );
        }
        else
        {
            Debug.LogError(
                "Nenhuma arma inicial foi selecionada!"
            );
        }

        AtualizarHUD();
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
            Direcao = context.ReadValue<Vector2>().normalized;
        else if (context.canceled)
            Direcao = Vector2.zero;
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
                levelUpUI.SolicitarEscolha();
            else
                Debug.LogError("LevelUpUI não encontrado na cena.");
        }

        AtualizarHUD();
    }

    public void GanharDinheiro(float quantidade)
    {
        Dinheiro += quantidade;
    }

    // LUVA
    public void MelhorarLuva()
    {
        NivelLuva++;
        AtualizarBonusArmas();

        Debug.Log("Luva nível " + NivelLuva);
    }

    // CAPACETE
    public void MelhorarCapacete()
    {
        NivelCapacete++;

        if (damageable != null)
            damageable.AumentarVidaMaxima(aumentoVidaPorCapacete);

        AtualizarHUD();

        Debug.Log("Capacete nível " + NivelCapacete);
    }

    // LIVRO
    public void MelhorarLivro()
    {
        NivelLivro++;
        AtualizarBonusArmas();

        Debug.Log("Livro nível " + NivelLivro);
    }

    private void AtualizarBonusArmas()
    {
        if (sistemaArmas == null)
            sistemaArmas = GetComponentInChildren<SistemaArmas>(true);

        if (sistemaArmas != null)
            sistemaArmas.AtualizarBonusGlobais();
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

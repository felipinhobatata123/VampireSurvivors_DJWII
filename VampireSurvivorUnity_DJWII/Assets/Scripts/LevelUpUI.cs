
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class LevelUpUI : MonoBehaviour
{
    [Serializable]
    private class ItemDisponivel
    {
        public TipoArma tipo;
        public string nome;
        public Sprite icone;
    }

    [Header("Painel")]
    [SerializeField] private GameObject painelEscolha;

    [Header("Botões de melhoria")]
    [SerializeField] private Button[] botoes = new Button[3];

    [Header("Ícones dos botões")]
    [SerializeField] private Image[] iconesBotoes = new Image[3];

    [Header("Botão da roleta")]
    [SerializeField] private Button botaoRoletar;
    [SerializeField] private TMP_Text textoCustoRoleta;

    [Header("Configuração da roleta")]
    [SerializeField] private int custoRoleta = 100;

    [Header("Itens disponíveis")]
    [SerializeField] private List<ItemDisponivel> itensDisponiveis =
        new List<ItemDisponivel>();

    [Header("Referências")]
    [SerializeField] private SistemaArmas sistemaArmas;
    [SerializeField] private Personagem player;

    private ItemDisponivel[] opcoesAtuais;
    private ItemDisponivel[] opcoesIniciais;

    private UnityAction[] callbacks;
    private UnityAction callbackRoleta;

    private int escolhasPendentes;

    private bool painelAberto;
    private bool escolhaInicialSolicitada;

    private float escalaAnterior;
    private bool audioAnterior;

    private void Awake()
    {
        if (painelEscolha != null)
            painelEscolha.SetActive(false);
        else
            Debug.LogError("Painel de escolha não configurado.");

        if (sistemaArmas == null)
            sistemaArmas = FindFirstObjectByType<SistemaArmas>();

        if (player == null)
            player = FindFirstObjectByType<Personagem>();

        opcoesAtuais = new ItemDisponivel[botoes.Length];
        callbacks = new UnityAction[botoes.Length];

        ConfigurarBotoes();

        if (textoCustoRoleta != null)
            textoCustoRoleta.text = $"ROLETAR\n${custoRoleta}";
    }

    private void ConfigurarBotoes()
    {
        for (int i = 0; i < botoes.Length; i++)
        {
            if (botoes[i] == null)
            {
                Debug.LogError("Botão " + i + " não configurado.");
                continue;
            }

            int indice = i;

            callbacks[i] = () => Escolher(indice);

            botoes[i].onClick.AddListener(callbacks[i]);
        }

        if (botaoRoletar != null)
        {
            callbackRoleta = Roletar;
            botaoRoletar.onClick.AddListener(callbackRoleta);
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < botoes.Length; i++)
        {
            if (botoes[i] != null && callbacks[i] != null)
                botoes[i].onClick.RemoveListener(callbacks[i]);
        }

        if (botaoRoletar != null && callbackRoleta != null)
            botaoRoletar.onClick.RemoveListener(callbackRoleta);

        if (painelAberto)
        {
            Time.timeScale = escalaAnterior;
            AudioListener.pause = audioAnterior;
        }
    }

    public void IniciarEscolhaInicial()
    {
        if (escolhaInicialSolicitada)
            return;

        escolhaInicialSolicitada = true;
        SolicitarEscolha();
    }

    public void SolicitarEscolha()
    {
        escolhasPendentes++;

        if (painelAberto)
            return;

        AbrirPainel();
    }

    private void AbrirPainel()
    {
        if (painelEscolha == null)
            return;

        escalaAnterior = Time.timeScale;
        audioAnterior = AudioListener.pause;

        Time.timeScale = 0f;
        AudioListener.pause = true;

        painelAberto = true;
        painelEscolha.SetActive(true);

        opcoesIniciais = null;

        MostrarOpcoes();
        AtualizarBotaoRoleta();
    }

    private List<ItemDisponivel> ObterItensUnicos()
    {
        List<ItemDisponivel> resultado =
            new List<ItemDisponivel>();

        HashSet<TipoArma> tiposEncontrados =
            new HashSet<TipoArma>();

        foreach (ItemDisponivel item in itensDisponiveis)
        {
            if (item == null)
                continue;

            if (tiposEncontrados.Contains(item.tipo))
                continue;

            tiposEncontrados.Add(item.tipo);
            resultado.Add(item);
        }

        return resultado;
    }

    private void Embaralhar(List<ItemDisponivel> lista)
    {
        for (int i = 0; i < lista.Count; i++)
        {
            int indiceAleatorio =
                UnityEngine.Random.Range(i, lista.Count);

            ItemDisponivel temporario = lista[i];

            lista[i] = lista[indiceAleatorio];
            lista[indiceAleatorio] = temporario;
        }
    }

    private void MostrarOpcoes()
    {
        List<ItemDisponivel> disponiveis = ObterItensUnicos();

        if (disponiveis.Count == 0)
        {
            Debug.LogError("Nenhum item disponível para escolha.");

            escolhasPendentes = 0;
            FecharPainel();

            return;
        }

        Embaralhar(disponiveis);

        int quantidade = Mathf.Min(
            botoes.Length,
            disponiveis.Count
        );

        for (int i = 0; i < botoes.Length; i++)
        {
            bool possuiItem = i < quantidade;

            if (botoes[i] != null)
            {
                botoes[i].gameObject.SetActive(possuiItem);
            }

            if (!possuiItem)
            {
                opcoesAtuais[i] = null;

                AtualizarVisualBotao(i);

                continue;
            }

            opcoesAtuais[i] = disponiveis[i];

            AtualizarVisualBotao(i);
        }

        // Salva a combinação original deste level up.
        if (opcoesIniciais == null)
        {
            opcoesIniciais =
                new ItemDisponivel[opcoesAtuais.Length];

            Array.Copy(
                opcoesAtuais,
                opcoesIniciais,
                opcoesAtuais.Length
            );
        }
    }

    private void AtualizarVisualBotao(int indice)
    {
        if (indice < 0 || indice >= opcoesAtuais.Length)
            return;

        ItemDisponivel item = opcoesAtuais[indice];

        // Atualiza o texto do botão.
        if (botoes[indice] != null)
        {
            TMP_Text textoBotao =
                botoes[indice].GetComponentInChildren<TMP_Text>(true);

            if (textoBotao != null)
            {
                textoBotao.text = item != null
                    ? ObterTextoOpcao(item)
                    : "";
            }
        }

        // Atualiza o ícone do botão.
        if (iconesBotoes != null &&
            indice < iconesBotoes.Length &&
            iconesBotoes[indice] != null)
        {
            Image imagem = iconesBotoes[indice];

            imagem.sprite = item != null
                ? item.icone
                : null;

            imagem.preserveAspect = true;
            imagem.raycastTarget = false;

            imagem.enabled =
                item != null && item.icone != null;
        }
    }

    private void Roletar()
    {
        if (!painelAberto)
            return;

        if (player == null)
        {
            Debug.LogError("Personagem não encontrado.");
            return;
        }

        if (player.Dinheiro < custoRoleta)
        {
            Debug.Log("Dinheiro insuficiente para roletar.");
            return;
        }

        // Cobra pela tentativa.
        player.Dinheiro -= custoRoleta;

        float resultado = UnityEngine.Random.Range(0f, 100f);

        if (resultado < 20f)
        {
            // 20%: falha.
            Debug.Log("A roleta falhou! As opções continuam iguais.");
        }
        else if (resultado < 25f)
        {
            // 5%: jackpot.
            GanharItensIniciais();

            Debug.Log("JACKPOT! Você ganhou as três melhorias!");
            return;
        }
        else
        {
            // 75%: nova combinação.
            SortearNovasOpcoes();

            Debug.Log("A roleta trocou suas opções!");
        }

        AtualizarBotaoRoleta();
    }

    private void SortearNovasOpcoes()
    {
        List<ItemDisponivel> disponiveis = ObterItensUnicos();

        if (disponiveis.Count <= botoes.Length)
        {
            Debug.LogWarning(
                "Não existem itens suficientes para trocar a combinação."
            );

            return;
        }

        List<ItemDisponivel> novasOpcoes =
            new List<ItemDisponivel>();

        do
        {
            Embaralhar(disponiveis);

            novasOpcoes.Clear();

            for (int i = 0; i < botoes.Length; i++)
                novasOpcoes.Add(disponiveis[i]);

        } while (MesmaCombinacao(novasOpcoes));

        for (int i = 0; i < botoes.Length; i++)
            opcoesAtuais[i] = novasOpcoes[i];

        AtualizarTextosBotoes();
    }

    private bool MesmaCombinacao(
        List<ItemDisponivel> novasOpcoes
    )
    {
        if (opcoesAtuais == null)
            return false;

        for (int i = 0; i < novasOpcoes.Count; i++)
        {
            bool encontrou = false;

            for (int j = 0; j < opcoesAtuais.Length; j++)
            {
                if (opcoesAtuais[j] != null &&
                    novasOpcoes[i].tipo == opcoesAtuais[j].tipo)
                {
                    encontrou = true;
                    break;
                }
            }

            if (!encontrou)
                return false;
        }

        return novasOpcoes.Count == opcoesAtuais.Length;
    }

    private void GanharItensIniciais()
    {
        if (opcoesIniciais == null || sistemaArmas == null)
            return;

        foreach (ItemDisponivel item in opcoesIniciais)
        {
            if (item != null)
                sistemaArmas.Equipar(item.tipo);
        }

        // O jackpot consome a escolha inteira.
        escolhasPendentes--;

        if (escolhasPendentes > 0)
        {
            opcoesIniciais = null;

            MostrarOpcoes();
            AtualizarBotaoRoleta();
        }
        else
        {
            FecharPainel();
        }
    }

    private void AtualizarTextosBotoes()
    {
        for (int i = 0; i < botoes.Length; i++)
        {
            AtualizarVisualBotao(i);
        }
    }

    private void AtualizarBotaoRoleta()
    {
        if (botaoRoletar == null)
            return;

        bool temDinheiro =
            player != null && player.Dinheiro >= custoRoleta;

        botaoRoletar.interactable = temDinheiro;

        if (textoCustoRoleta != null)
            textoCustoRoleta.text = $"ROLETAR\n${custoRoleta}";
    }

    private void Escolher(int indice)
    {
        if (!painelAberto)
            return;

        if (indice < 0 || indice >= opcoesAtuais.Length)
            return;

        ItemDisponivel item = opcoesAtuais[indice];

        if (item == null)
            return;

        if (sistemaArmas == null)
            sistemaArmas = FindFirstObjectByType<SistemaArmas>();

        if (sistemaArmas == null)
        {
            Debug.LogError("SistemaArmas não encontrado.");
            return;
        }

        sistemaArmas.Equipar(item.tipo);

        escolhasPendentes--;

        if (escolhasPendentes > 0)
        {
            opcoesIniciais = null;

            MostrarOpcoes();
            AtualizarBotaoRoleta();
        }
        else
        {
            FecharPainel();
        }
    }

    private void FecharPainel()
    {
        if (painelEscolha != null)
            painelEscolha.SetActive(false);

        painelAberto = false;
        opcoesIniciais = null;

        Time.timeScale = escalaAnterior;
        AudioListener.pause = audioAnterior;
    }

    private string ObterTextoOpcao(ItemDisponivel item)
    {
        if (sistemaArmas == null)
            return item.nome;

        int proximoNivel =
            sistemaArmas.ObterNivel(item.tipo) + 1;

        string melhoria;

        switch (item.tipo)
        {
            case TipoArma.Luva:
                melhoria = "Cooldown global";
                break;

            case TipoArma.Capacete:
                melhoria = "Vida máxima";
                break;

            case TipoArma.Livro:
                melhoria = "Dano global";
                break;

            case TipoArma.EspadaCone:
                melhoria = proximoNivel == 1
                    ? "Desbloqueio"
                    : proximoNivel % 2 == 0
                        ? "Cooldown"
                        : "Alcance";
                break;

            case TipoArma.Attack:
            case TipoArma.CajadoTrovao:
                melhoria = proximoNivel == 1
                    ? "Desbloqueio"
                    : proximoNivel % 2 == 0
                        ? "Cooldown"
                        : "Dano";
                break;

            default:
                melhoria = "Melhoria";
                break;
        }

        return $"{item.nome}\nNível {proximoNivel} • {melhoria}";
    }
}

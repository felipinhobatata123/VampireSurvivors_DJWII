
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
    }

    [Header("Painel")]
    [SerializeField] private GameObject painelEscolha;

    [Header("Botões")]
    [SerializeField] private Button[] botoes = new Button[3];

    [Header("Itens disponíveis")]
    [SerializeField] private List<ItemDisponivel> itensDisponiveis =
        new List<ItemDisponivel>();

    [Header("Sistema de armas")]
    [SerializeField] private SistemaArmas sistemaArmas;

    private ItemDisponivel[] opcoesAtuais;
    private UnityAction[] callbacks;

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

        opcoesAtuais = new ItemDisponivel[botoes.Length];
        callbacks = new UnityAction[botoes.Length];

        ConfigurarBotoes();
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
    }

    private void OnDestroy()
    {
        for (int i = 0; i < botoes.Length; i++)
        {
            if (botoes[i] != null && callbacks[i] != null)
                botoes[i].onClick.RemoveListener(callbacks[i]);
        }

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

        MostrarOpcoes();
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

        // Embaralha os itens para o sorteio.

        for (int i = 0; i < disponiveis.Count; i++)
        {
            int indiceAleatorio = UnityEngine.Random.Range(
                i,
                disponiveis.Count
            );

            ItemDisponivel temporario = disponiveis[i];

            disponiveis[i] = disponiveis[indiceAleatorio];

            disponiveis[indiceAleatorio] = temporario;
        }

        int quantidade = Mathf.Min(
            botoes.Length,
            disponiveis.Count
        );

        for (int i = 0; i < botoes.Length; i++)
        {
            if (botoes[i] == null)
                continue;

            bool possuiItem = i < quantidade;

            botoes[i].gameObject.SetActive(possuiItem);

            if (!possuiItem)
            {
                opcoesAtuais[i] = null;
                continue;
            }

            ItemDisponivel item = disponiveis[i];

            opcoesAtuais[i] = item;

            TMP_Text textoBotao =
                botoes[i].GetComponentInChildren<TMP_Text>(true);

            if (textoBotao != null)
            {
                textoBotao.text = ObterTextoOpcao(item);
            }
            else
            {
                Debug.LogWarning(
                    "Botão sem texto TextMeshPro: " +
                    botoes[i].name
                );
            }
        }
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
            MostrarOpcoes();
        }
        else
        {
            FecharPainel();
        }
    }

    private void FecharPainel()
    {
        painelEscolha.SetActive(false);

        painelAberto = false;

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

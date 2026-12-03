
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelecaoArmaInicial : MonoBehaviour
{
    public static bool PossuiEscolha { get; private set; }

    public static TipoArma ArmaEscolhida { get; private set; }

    [Header("Configuração")]
    [SerializeField] private string nomeCenaJogo = "Scene1";

    public void EscolherAttack()
    {
        Selecionar(TipoArma.Attack);
    }

    public void EscolherEspada()
    {
        Selecionar(TipoArma.EspadaCone);
    }

    public void EscolherTrovao()
    {
        Selecionar(TipoArma.CajadoTrovao);
    }

    private void Selecionar(TipoArma arma)
    {
        ArmaEscolhida = arma;
        PossuiEscolha = true;

        Debug.Log("Arma selecionada: " + arma);

        SceneManager.LoadScene(nomeCenaJogo);
    }
}

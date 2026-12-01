using UnityEngine;

public class SistemaArmas : MonoBehaviour
{
    [SerializeField] private ArmaEspadaCone espada;
    [SerializeField] private CajadoTrovao cajadoTrovao;

    private void Awake()
    {
        if (espada == null)
            espada = GetComponent<ArmaEspadaCone>();

        if (cajadoTrovao == null)
            cajadoTrovao = GetComponent<CajadoTrovao>();
    }

    public void Equipar(TipoArma tipo)
    {
        switch (tipo)
        {
            case TipoArma.EspadaCone:

                if (espada != null)
                    espada.Ativar();
                else
                    Debug.LogError("ArmaEspadaCone não encontrada no jogador.");

                break;

            case TipoArma.CajadoTrovao:

                if (cajadoTrovao != null)
                    cajadoTrovao.Ativar();
                else
                    Debug.LogError("CajadoTrovao não encontrado no jogador.");

                break;
        }
    }
}
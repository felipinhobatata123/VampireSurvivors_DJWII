using UnityEngine;

public class SistemaArmas : MonoBehaviour
{
    [SerializeField] private PlayerAttack attack;
    [SerializeField] private ArmaEspadaCone espada;
    [SerializeField] private CajadoTrovao cajadoTrovao;

    private void Awake()
    {
        if (attack == null)
            attack = GetComponentInChildren<PlayerAttack>(true);

        if (espada == null)
            espada = GetComponentInChildren<ArmaEspadaCone>(true);

        if (cajadoTrovao == null)
            cajadoTrovao = GetComponentInChildren<CajadoTrovao>(true);
    }

    public void Equipar(TipoArma tipo)
    {
        switch (tipo)
        {
            case TipoArma.Attack:

                if (attack != null)
                    attack.Ativar();
                else
                    Debug.LogError("PlayerAttack não encontrado no jogador.");

                break;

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
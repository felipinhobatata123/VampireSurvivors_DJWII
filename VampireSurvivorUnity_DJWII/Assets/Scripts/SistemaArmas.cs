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
                    attack.MelhorarNivel();
                else
                    Debug.LogError(
                        "PlayerAttack não encontrado no jogador."
                    );

                break;

            case TipoArma.EspadaCone:

                if (espada != null)
                    espada.MelhorarNivel();
                else
                    Debug.LogError(
                        "ArmaEspadaCone não encontrada no jogador."
                    );

                break;

            case TipoArma.CajadoTrovao:

                if (cajadoTrovao != null)
                    cajadoTrovao.MelhorarNivel();
                else
                    Debug.LogError(
                        "CajadoTrovao não encontrado no jogador."
                    );

                break;
        }
    }

    public int ObterNivel(TipoArma tipo)
    {
        switch (tipo)
        {
            case TipoArma.Attack:
                return attack != null ? attack.Nivel : 0;

            case TipoArma.EspadaCone:
                return espada != null ? espada.Nivel : 0;

            case TipoArma.CajadoTrovao:
                return cajadoTrovao != null ? cajadoTrovao.Nivel : 0;

            default:
                return 0;
        }
    }
}
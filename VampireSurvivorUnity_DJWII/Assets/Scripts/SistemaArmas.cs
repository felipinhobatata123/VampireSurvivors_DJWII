
using UnityEngine;

public class SistemaArmas : MonoBehaviour
{
    [SerializeField] private PlayerAttack attack;
    [SerializeField] private ArmaEspadaCone espada;
    [SerializeField] private CajadoTrovao cajadoTrovao;
    [SerializeField] private Personagem personagem;

    private void Awake()
    {
        if (attack == null)
            attack = GetComponentInChildren<PlayerAttack>(true);

        if (espada == null)
            espada = GetComponentInChildren<ArmaEspadaCone>(true);

        if (cajadoTrovao == null)
            cajadoTrovao = GetComponentInChildren<CajadoTrovao>(true);

        if (personagem == null)
            personagem = GetComponentInParent<Personagem>();

        if (personagem == null)
            personagem = FindFirstObjectByType<Personagem>();
    }

    public void Equipar(TipoArma tipo)
    {
        switch (tipo)
        {
            case TipoArma.Attack:

                if (attack != null)
                    attack.MelhorarNivel();
                else
                    Debug.LogError("PlayerAttack não encontrado.");

                break;

            case TipoArma.EspadaCone:

                if (espada != null)
                    espada.MelhorarNivel();
                else
                    Debug.LogError("ArmaEspadaCone não encontrada.");

                break;

            case TipoArma.CajadoTrovao:

                if (cajadoTrovao != null)
                    cajadoTrovao.MelhorarNivel();
                else
                    Debug.LogError("CajadoTrovao não encontrado.");

                break;

            case TipoArma.Luva:

                if (personagem != null)
                    personagem.MelhorarLuva();

                break;

            case TipoArma.Capacete:

                if (personagem != null)
                    personagem.MelhorarCapacete();

                break;

            case TipoArma.Livro:

                if (personagem != null)
                    personagem.MelhorarLivro();

                break;
        }
    }

    public void AtualizarBonusGlobais()
    {
        if (attack != null)
            attack.AtualizarBonusGlobais();

        if (espada != null)
            espada.AtualizarBonusGlobais();

        if (cajadoTrovao != null)
            cajadoTrovao.AtualizarBonusGlobais();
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

            case TipoArma.Luva:
                return personagem != null ? personagem.NivelLuva : 0;

            case TipoArma.Capacete:
                return personagem != null ? personagem.NivelCapacete : 0;

            case TipoArma.Livro:
                return personagem != null ? personagem.NivelLivro : 0;

            default:
                return 0;
        }
    }
}

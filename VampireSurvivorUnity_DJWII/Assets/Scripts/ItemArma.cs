using UnityEngine;

public enum TipoArma
{
    EspadaCone,
    CajadoTrovao
}

public class ItemArma : MonoBehaviour
{
    [SerializeField] private TipoArma tipoArma;

    public TipoArma Tipo => tipoArma;
}
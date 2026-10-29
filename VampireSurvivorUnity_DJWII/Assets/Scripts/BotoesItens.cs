using UnityEngine;

public class BotoesItens : MonoBehaviour
{
    [SerializeField]private GameObject Item;
    [SerializeField]private SistemaPartida SistemaPartida;
    public void Itens()
    {
        SistemaPartida.ItensPlayer(Item);
        this.gameObject.SetActive(false);
    }
}

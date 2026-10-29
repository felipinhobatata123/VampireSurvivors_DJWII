using UnityEngine;

public class SistemaPartida : MonoBehaviour
{
    //[SerializeField]private GameObject Player;
    [SerializeField]private Personagem Player;
    public void ItensPlayer(GameObject Item)
    {
        Player.ReceberItem(Item);
    }
}

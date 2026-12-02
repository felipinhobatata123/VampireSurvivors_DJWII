using UnityEngine;

public class Orbe : MonoBehaviour
{
    [Header("Recompensas")]

    [SerializeField] private int valorXP = 25;
    [SerializeField] private float dinheiroGanho = 100f;

    public void ConfigurarXP(int valor)
    {
        valorXP = Mathf.Max(0, valor);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        Personagem personagem = collider.GetComponent<Personagem>();

        if (personagem == null)
            personagem = collider.GetComponentInParent<Personagem>();

        if (personagem == null)
            return;

        personagem.GanharXP(valorXP);
        personagem.GanharDinheiro(dinheiroGanho);

        Destroy(gameObject);
    }
}
using UnityEngine;
using System.Collections;
public class Orbe : MonoBehaviour
{
    [SerializeField]private Personagem PersonagemAtual;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.transform.CompareTag("Player"))
        {
            PersonagemAtual = collider.transform.GetComponent<Personagem>();
            PersonagemAtual.GanharXP(100);
            PersonagemAtual.GanharDinheiro(100);
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using UnityEngine;
using System.Collections;
public class Bau : MonoBehaviour
{
    private float Numero;
    [SerializeField]private GameObject Item1;
    [SerializeField]private GameObject Item2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(this.transform.position.x <= 30000)
        {
            StartCoroutine(Destruir());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            Numero = Random.Range(1,10);
            if(Numero >= 6)
            {
                Item1.SetActive(true);
                Destroy(this.gameObject);
            }
            else
            {
                Item2.SetActive(true);
                Destroy(this.gameObject);
            }
        }
    }

    IEnumerator Destruir()
    {
        yield return new WaitForSeconds(30f);
        Destroy(this.gameObject);
    }
}

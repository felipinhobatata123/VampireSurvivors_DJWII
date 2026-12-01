using UnityEngine;
using System.Collections;
public class DestruirTeste : MonoBehaviour
{
    [SerializeField]private float Tempo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(this.transform.position.x < 30000)
        {
            StartCoroutine(Destruir());
        }
    }

    IEnumerator Destruir()
    {
        yield return new WaitForSeconds(Tempo);
        Destroy(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using UnityEngine;
using System.Collections;
public class DestruirColisao : MonoBehaviour
{
    [SerializeField]private float Tempo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnTriggerStay2D(Collider2D collider)
    {
        if(collider.gameObject)
        {
            StartCoroutine(Destruir());
        }
    }

    IEnumerator Destruir()
    {
        yield return new WaitForSeconds(Tempo);
        Destroy(this.gameObject);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

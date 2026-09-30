using UnityEngine;
using System.Collections;
public class PeçaPadrao : MonoBehaviour
{
    [SerializeField]private float Espaço;
    [SerializeField]private GameObject Peça;

    [SerializeField]private Transform PeçaOrigem;

    private Vector3 PosiçaoGerar;

    [SerializeField]private float Tempo;
    [SerializeField]private float DistanciaLimite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Gerar());
    }

    // Update is called once per frame
    void Update()
    {
        if(Mathf.Abs(this.transform.position.x) > Mathf.Abs(DistanciaLimite) || Mathf.Abs(this.transform.position.y) > Mathf.Abs(DistanciaLimite))
        {
            Destroy(this.gameObject);
        }

    }

    IEnumerator Gerar()
    {

        yield return new WaitForSeconds(Tempo);
        
        if(PeçaOrigem.position.x == this.transform.position.x)
        {
            
            if(PeçaOrigem.position.y > this.transform.position.y)
            {
                PosiçaoGerar = new Vector3(this.transform.position.x, this.transform.position.y - Espaço, this.transform.position.z);
                Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);

                PosiçaoGerar = new Vector3(this.transform.position.x - Espaço, this.transform.position.y, this.transform.position.z);
                Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);

                PosiçaoGerar = new Vector3(this.transform.position.x + Espaço, this.transform.position.y, this.transform.position.z);
                Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);
            }
            
            
            
            if(PeçaOrigem.position.y < this.transform.position.y)
            {
                PosiçaoGerar = new Vector3(this.transform.position.x, this.transform.position.y + Espaço, this.transform.position.z);
                Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);

                PosiçaoGerar = new Vector3(this.transform.position.x - Espaço, this.transform.position.y, this.transform.position.z);
                Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);

                PosiçaoGerar = new Vector3(this.transform.position.x + Espaço, this.transform.position.y, this.transform.position.z);
                Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);
            }
        }
        else
        {
            if(PeçaOrigem.position.x > this.transform.position.x)
            {
                PosiçaoGerar = new Vector3(this.transform.position.x - Espaço, this.transform.position.y, this.transform.position.z);
                Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);
            }
            if(PeçaOrigem.position.x < this.transform.position.x)
            {
                PosiçaoGerar = new Vector3(this.transform.position.x + Espaço, this.transform.position.y, this.transform.position.z);
                Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);
            }   
        }
        
    }
}

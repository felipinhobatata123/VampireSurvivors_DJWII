using UnityEngine;

public class PeçaInicial : MonoBehaviour
{
    [SerializeField]private Vector3 PosiçaoGerar;
    [SerializeField]private float Distancia;
    [SerializeField]private GameObject Peça;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
        PosiçaoGerar = new Vector3(this.transform.position.x + Distancia, this.transform.position.y, this.transform.position.z);
        Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);
        
        PosiçaoGerar = new Vector3(this.transform.position.x - Distancia, this.transform.position.y, this.transform.position.z);
        Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);

        PosiçaoGerar = new Vector3(this.transform.position.x, this.transform.position.y + Distancia, this.transform.position.z);
        Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);

        PosiçaoGerar = new Vector3(this.transform.position.x, this.transform.position.y - Distancia, this.transform.position.z);
        Instantiate(Peça, PosiçaoGerar, Peça.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

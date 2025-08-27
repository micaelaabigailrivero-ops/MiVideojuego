using UnityEngine;

public class PlataformaenMovimiento : MonoBehaviour
{
    public GameObject ObjetoAmover;

    public Transform Inicio;
    public Transform Final;

    public float Velocidad;

    private Vector3 MoverHacia;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoverHacia = Final.position; 
    }

    // Update is called once per frame
    void Update()
    {
        ObjetoAmover.transform.position = Vector3.MoveTowards(ObjetoAmover.transform.position, MoverHacia, Velocidad * Time.deltaTime);

        if(ObjetoAmover.transform.position == Final.position)
        {
            MoverHacia = Inicio.position;
        }
        if (ObjetoAmover.transform.position == Inicio.position)
        {
            MoverHacia = Final.position;
        }
    }
}

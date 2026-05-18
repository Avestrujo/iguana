using UnityEngine;

public class diez : MonoBehaviour
{
    public GameObject whiteObj;
    public GameObject blackObj;
    int CantidadCasillas = 8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < CantidadCasillas; i++)
        {
            for (int j = 0; j < CantidadCasillas; j++)
            {
                if ((i + j) % 2 == 0)
                {
                    GameObject obj = Instantiate(whiteObj);
                    obj.transform.position = new Vector3(i, j, 0);
                }
                else
                {
                    GameObject obj2 = Instantiate(blackObj);
                    obj2.transform.position = new Vector3(i, j, 0);

                }
    
            }
        
        }
        //%2 == 0 es par, %2 == 1 es impar  SI (COLUMNAS MAS FILLAS ES PAR) CREO BLOQUE BLANCO CASO CONTRARIO CREO BLOQUE NEGRO

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

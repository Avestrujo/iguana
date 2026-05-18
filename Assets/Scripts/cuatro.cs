using UnityEngine;

public class cuatro : MonoBehaviour
{
    public int Energía;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i =20; i > 0; i--)
        {
            /* if (i == 0)
             {
                 print("Energía agotada");
                 break;
             }*/
            print(i);
        }

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

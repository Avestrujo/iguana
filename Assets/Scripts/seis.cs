using UnityEngine;

public class seis : MonoBehaviour
{
    public int HacerDaño;
    public bool EnemigoAtacando;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            if (EnemigoAtacando == true)
            {
               TestMethod("Daño recibido: " + HacerDaño);
            }

        }
        
        
    }

    // Update is called once per frame
    void Update()
    { 
        
    }
    public void TestMethod(string item)
    {
        Debug.Log(HacerDaño);
    }

}

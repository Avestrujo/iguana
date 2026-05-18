using UnityEngine;

public class dos : MonoBehaviour
{
    public string[] objetos = new string[] {"espada", "escudo", "flauta", "llave", "sombrilla" };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(string item in objetos)
        {
            if (item == "llave")
            {
                Debug.Log(item);
                break;
            }
            print(item);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

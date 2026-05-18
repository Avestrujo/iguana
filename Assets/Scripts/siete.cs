using System.Collections.Generic;
using UnityEngine;

public class siete : MonoBehaviour
{
    List<string> objetos = new List<string>() { "Pan", "Pez", "Pollo", "Katana", "Pistola" };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < objetos.Count; i++)
        {
            TestMethod(objetos[i]);
        }
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TestMethod(string item)
    {
        Debug.Log("este objeto es un/a: " + item);
    }
}

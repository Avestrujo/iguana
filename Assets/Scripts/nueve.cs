using System.Collections.Generic;
using UnityEngine;

public class nueve : MonoBehaviour
{
    public List<string> objetos = new List<string>() {"vidrio", "cuarzo", "titanio", "diamante", "cianita", "cobre", "plata"};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (string item in objetos)
        {
            if (item == "diamante" || item == "cianita")
            {
                TestMethod(item);
            }
            
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TestMethod(string item)
    {
        Debug.Log("Objeto raro encontrado: " + item);
    }
}

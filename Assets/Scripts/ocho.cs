using System.Collections.Generic;
using UnityEngine;

public class ocho : MonoBehaviour
{
    List<string> enemigos = new List<string>() {"zombie", "murciélago", "esqueleto", "piraña", "guardian", "calamar", "fantasma"};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (string item in enemigos)
        {
            if (item == "zombie" || item == "esqueleto" || item == "fantasma")
            {
                continue;
              
            }
            TestMethod(item);

        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TestMethod(string item)
    {
        Debug.Log("Esta vivo: " + item);
    }
}

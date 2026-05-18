using System.Collections.Generic;
using UnityEngine;

public class cinco : MonoBehaviour
{
    List<string> Enemigos = new List<string>() {"Maniquí", "Robot", "Minotauro", "Boss", "Mono"};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      foreach (string item in Enemigos)
        {
            if (item == "Boss")
            {
                Debug.Log("Jefe encontrado");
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

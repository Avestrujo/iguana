using System.Collections.Generic;
using UnityEngine;

public class uno : MonoBehaviour
{
    public List<string> Enemigos = new List<string>() {"zombie", "vampiro", "esqueleto", "araña", "guardian"};
    public List<string> EnemigosDerrotados = new List<string>() {"zombie", "esqueleto"}; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (string item in Enemigos)
        {
            

            if (item == EnemigosDerrotados[0 ] || item == EnemigosDerrotados[1])
            {
                print("El enemigo derrotado es :" + item);
                continue;  
            }
            print( "El enemigo  esta vivo :  " +item);
            
            
            
            /*if (item == "zombie" || item == "esqueleto")
              {
                continue;
              }
               print(item);*/
            //TestMethod(); 
        }

        /*TestMethod2("pollo");
        TestMethod2("arbol");
        TestMethod2("adasda");*/
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    /*public void TestMethod()
    {
        Debug.Log("Hola!");
    }
    public void TestMethod2(string item)
    {
        Debug.Log("Hola!" +item);
    }*/
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    public int Entero = 15;
    public float Decimal = 3.141592653f;
    public string Palabra = "Unidad";
    public bool Verdad = true;

    // Start is called before the first frame update
    void Start()
    {
    Debug.Log(Entero);
    Debug.Log(Decimal);
    Debug.Log(Palabra);
    Debug.Log(Verdad);
    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

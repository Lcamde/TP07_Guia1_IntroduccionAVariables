using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculos : MonoBehaviour
{
    public int Num1 = 12;
    public int Num2 = 13;
    public int Resultado;
    // Start is called before the first frame update
    void Start()
    {
        Resultado = Num1 + Num2;
        Debug.Log(Resultado);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public string Nombre = "Lucio";
    public int Edad = 16;
    public float Estatura = 1.93f;
    public bool esDonante = true;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log($"Mi nombre es {Nombre}, tengo {Edad}, mido {Estatura} metros y es {esDonante} que soy donante de órganos.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

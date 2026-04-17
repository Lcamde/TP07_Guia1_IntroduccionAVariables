using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculoPersonalizados : MonoBehaviour
{
    public float Decimal1;
    public float Decimal2;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log($"El resultado de la suma entre {Decimal1} y {Decimal2} es {Decimal1 + Decimal2}");
        Debug.Log($"El resultado de la resta entre {Decimal1} y {Decimal2} es {Decimal1 - Decimal2}");
        Debug.Log($"El resultado de la multiplicacion entre {Decimal1} y {Decimal2} es {Decimal1 * Decimal2}");
        Debug.Log($"El resultado de la division entre {Decimal1} y {Decimal2} es {Decimal1 / Decimal2}");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

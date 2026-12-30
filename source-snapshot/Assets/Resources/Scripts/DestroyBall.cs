using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyBall : MonoBehaviour
{
    public float tiempoDeEspera = 2.0f; // Tiempo en segundos antes de eliminar el prefab.
    //private Animator animador; // Estancia de animator

    private void Start()
    {
        // Llama a la función EliminarPrefab con un retraso de tiempo.
        //animador = GetComponent<Animator>();
        Invoke("EliminarPrefab", tiempoDeEspera);
    }

    private void EliminarPrefab()
    {
        
        // Destruye el prefab después del tiempo especificado.
        Destroy(gameObject);
        //animador.SetTrigger("Desaparecer");
  
    }
}

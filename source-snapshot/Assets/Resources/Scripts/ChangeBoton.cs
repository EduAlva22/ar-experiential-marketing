using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeBoton : MonoBehaviour
{
    [SerializeField] GameObject Objeto;
    [SerializeField] GameObject Objeto1;

    // Start is called before the first frame update
    public void Cambio()
    {
        if (Objeto.activeSelf)
        {
            Objeto.SetActive(false);
            Objeto1.SetActive(true);
        }
        else
        {
            Objeto.SetActive(true);
            Objeto1.SetActive(false);
        }
    }


}

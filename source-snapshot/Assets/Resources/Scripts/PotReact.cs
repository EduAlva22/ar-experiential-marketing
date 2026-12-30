using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotReact : MonoBehaviour
{
    private Collider _colliderPot;
    // Start is called before the first frame update
    void Start()
    {
        _colliderPot = GetComponent<Collider>();    
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RawWings"))
        {
            //Debug.Log("Entro una ala");
            OnDestroyWing();
            EventBus.Publish(new ScoreAdd());
        }
        //Debug.Log("Algo entro");
    }

    private void OnDestroyWing()
    {
        Destroy(gameObject);
    }

    // Update is called once per frame
    //void Update()
    //{
    //    
    //}
}

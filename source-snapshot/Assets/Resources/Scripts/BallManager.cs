using System;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class BallManager : MonoBehaviour
{
    [SerializeField] private GameObject _chickenPrefab;
    [SerializeField] private float _force;
    [SerializeField] private GameObject _body;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            //Debug.Log("Hubo touch");
            TouchBegan();
        }
    }

    private void TouchBegan()
    {
        GameObject newWing = Instantiate(_chickenPrefab);
        Pose poseBody = _body.transform.GetWorldPose();

        newWing.transform.position = poseBody.position + poseBody.forward;
        newWing.transform.LookAt(_body.transform);
        newWing.transform.SetParent(transform);


        Rigidbody chickenBody = newWing.GetComponent<Rigidbody>();
        chickenBody.velocity = Vector3.zero;
        chickenBody.AddForce(newWing.transform.forward * -_force);

        newWing.transform.Rotate(new Vector3(0, 90, 0));
        Invoke("DestroyObject", .5f);
    }

    private void DestroyObject()
    {
        if(transform.GetChild(0).gameObject != null)
        {
           GameObject wingInstance = transform.GetChild(0).gameObject;
           Destroy(wingInstance);
        }
    } 
}

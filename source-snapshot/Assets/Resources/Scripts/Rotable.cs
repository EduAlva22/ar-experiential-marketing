using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Rotable : MonoBehaviour
{
	[SerializeField] private InputAction pressed, axis;
	[SerializeField] private GameObject Camara_AR;
	[SerializeField] private GameObject objecto;


	private Camera camara_AR;
	private Transform cam;
	[SerializeField] private float speed = 1;
	[SerializeField] private bool inverted;
	private Vector2 rotation;
	private bool rotateAllowed;

	private void Awake()
	{
		camara_AR = Camara_AR.GetComponent<Camera>();
		//StopAllCoroutines();
		cam = camara_AR.transform;
		pressed.Enable();
		axis.Enable();
		//Debug.Log("Esto es awake");
		pressed.performed += _ => { StartCoroutine(Rotate()); };
		
		pressed.canceled += _ => { rotateAllowed = false; };
		axis.performed += context => { rotation = context.ReadValue<Vector2>(); };
	}

    private IEnumerator Rotate()
	{
		rotateAllowed = true;
        
		while (rotateAllowed)
		{
			// apply rotation
			rotation *= speed;
           
			objecto.transform.Rotate(Vector3.up * (inverted ? 1 : -1), rotation.x, Space.World);
			objecto.transform.Rotate(cam.right * (inverted ? -1 : 1), rotation.y, Space.World);
			

			yield return null;
		}
	}
}

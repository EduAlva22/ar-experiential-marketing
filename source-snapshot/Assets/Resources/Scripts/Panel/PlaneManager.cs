using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaneManager : MonoBehaviour
{
    [SerializeField] private ARPlaneManager aRPlane;
    [SerializeField] private GameObject videoPlayer;

    private List<ARPlane> planes = new List<ARPlane>();
    private GameObject model3DPlaced;

    private void OnEnable()
    {
        aRPlane.planesChanged += PlanesFound; 
    }

    private void OnDisable()
    {
        aRPlane.planesChanged -= PlanesFound;
    }

    private void PlanesFound(ARPlanesChangedEventArgs planeData)
    {
        if (planeData.added != null && planeData.added.Count > 0)
        {
            planes.AddRange(planeData.added);
        }

        foreach(var plane in planes)
        {
            //Revisamos que el area del plano se mayor a 0.4 y que el modelo 3D no haya sido puesto
            if(plane.extents.x * plane.extents.y >= 0.2 && model3DPlaced == null)
            {
                model3DPlaced = Instantiate(videoPlayer);
                float yOffset = model3DPlaced.transform.localScale.y / 2 ;
                //model3DPlaced.transform.position = new Vector3(plane.center.x, plane.center.y + yOffset, plane.center.z);
                model3DPlaced.transform.position = new Vector3(plane.center.x, plane.center.y , plane.center.z);
                //model3DPlaced.transform.forward = plane.normal;
            }
        }
        
    }

    public void StopPlaneDetection()
    {
        aRPlane.requestedDetectionMode = PlaneDetectionMode.None;
        foreach(var plane in planes)
        {
            plane.gameObject.SetActive(false);
        }
    }
    
}

using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{


    public Camera cam;
    public Transform followTarget;


    //starting Position of Parallax Object'

    Vector2 startingPosition;

    //starting Z of parallaz Object 

    float startingZ;

    //Distance that the camera has moved from the starting position of the parallax object 
    Vector2 camMoveSinceStart => (Vector2) cam.transform.position- startingPosition;
    float zDistanceFromTarget => transform.position.z - followTarget.transform.position.z;
    // If the Object is in front of the target ,use near  Clip plane and if behind target use far clip plane   
    float clippingPlane => (cam.transform.position.z + (zDistanceFromTarget > 0 ? cam.farClipPlane : cam.nearClipPlane ));
    // further  the object from player the faster the parallax effct object will move .Darg  its Z value closer to the target to make it move slower
    float parallaxFactor => Mathf.Abs(zDistanceFromTarget) / clippingPlane;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;
        startingZ = transform.position.z;
    }

    // Update is called once per frame
    void Update()
    {
        //when the target moves ,move the parallax object same distance times a multiplier
        Vector2 newPosition = startingPosition + camMoveSinceStart * parallaxFactor;

        //the X/Y position changes based on target travel speed times the parallax factor ,but z stays same 
        transform.position = new Vector3(newPosition.x,newPosition.y,startingZ);
    }
}

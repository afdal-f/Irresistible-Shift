using UnityEngine;

public class RaycastSystem : MonoBehaviour
{
    private RaycastHit inevitableHit;

    public float objectDetectBounds = 3f; 

    void Start()
    {
        
    }

    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * objectDetectBounds, Color.red);
        RayThingy();
    }

    void RayThingy()
    {
        Ray inevitableRayOfInteractableDoom = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(inevitableRayOfInteractableDoom, out inevitableHit, objectDetectBounds, LayerMask.GetMask("Interactable")))
        {
            Debug.Log("Hit " + inevitableHit.transform.name + " " + inevitableHit.distance + "m away from you. " + " You hit it at: " + inevitableHit.point);
        }
        else
        {
            Debug.Log("*not hitting smth cool*");
        }
    }
}

using UnityEngine;

public class Billboard : MonoBehaviour
{
    //[SerializeField] private Transform player;
    [SerializeField] Camera cam;

    void Start()
    {
        cam = Camera.main;
        
        if (cam == null)
            Debug.Log("no cam detected");
    }

    void LateUpdate()
    {
        if (cam == null)
        {
            cam = Camera.main;
            //Debug.Log("no cam detected but again");
        }
            
        
        //transform.position = player.position + Vector3.up * 1f;

        //transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);
        
        transform.forward = cam.transform.forward;
    }
}

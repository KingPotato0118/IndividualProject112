using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    private Transform targetPosition;
    private Camera cam;
    [SerializeField] private float changeHeight = 13f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<Camera>();

        cam.orthographicSize = changeHeight;
    }

    // Update is called once per frame
    void Update()
    {
        
        Vector3 targetPosition = player.transform.position;
        targetPosition.x += 5;
        targetPosition.y += 2;
        targetPosition.z = -1;


        if (targetPosition.y > changeHeight)
        {
            float scaledY =  (targetPosition.y - changeHeight) * 0.95f;
            cam.orthographicSize = changeHeight + scaledY;
            targetPosition.x += (targetPosition.y - changeHeight) * 0.6f;
            targetPosition.y -= (targetPosition.y - changeHeight) * 0.4f;
        }
        else if (cam.orthographicSize == 70)
        {
            cam.orthographicSize = 70;
        }
        else
        {
            cam.orthographicSize = changeHeight;
        }
        gameObject.transform.position = targetPosition;
    }
}

using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    private Transform targetPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPosition = player.transform.position;
        targetPosition.x = targetPosition.x;
        targetPosition.y = targetPosition.y;
        targetPosition.z = -1;
        gameObject.transform.position = targetPosition;
    }
}

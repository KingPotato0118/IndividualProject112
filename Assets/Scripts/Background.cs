using UnityEngine;

public class Background : MonoBehaviour
{
    [SerializeField] private Transform camera;
    
    void Update()
    {
        Vector3 targetPosition = new Vector3(camera.position.x, 40, 1);
        transform.position = targetPosition;
    }
}

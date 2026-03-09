using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    [Header("Smooth Settings")]
    public Vector3 offset = new Vector3(0f, 5.81f, -9.26f);
    public float followSpeed = 0.1f;
    public float rotationSpeed = 0.12f;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 desiredPosition = player.position + player.right * offset.x + player.up * offset.y + player.forward * offset.z;
        
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed);
        
        Vector3 lookDirection = (player.position - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed);
    }
}

using UnityEngine;

public class CameraSmoothDamp : MonoBehaviour
{
    public Transform playerTransform;
    public Vector3 offset = new Vector3(0f, 5f, -7f);


    void LateUpdate()
    {
        if (playerTransform == null) return;
        Vector3 targetPosition = playerTransform.position + offset;
        transform.position = targetPosition;
        transform.rotation = Quaternion.Euler(45,0,0);
    }
}
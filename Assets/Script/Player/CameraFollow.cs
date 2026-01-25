using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] float followSpeed = 10f;
    [SerializeField] Vector3 offset;

    void LateUpdate()
    {
        if (TurnManager.Instance == null) return;

        Transform target = TurnManager.Instance.GetCurrentCameraTarget();
        if (target == null) return;

        Vector3 desiredPosition = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, followSpeed * Time.deltaTime);
    }
}

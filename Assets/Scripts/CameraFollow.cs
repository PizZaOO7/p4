using UnityEngine;

/// <summary>
/// Камера, следящая за целью.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4f, -12f);
    public float positionSmooth = 3f;
    public float lookAhead = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-positionSmooth * Time.deltaTime));
        transform.LookAt(target.position + target.forward * lookAhead);
    }
}

using UnityEngine;

public class HeadsetTransformData : MonoBehaviour
{
    [SerializeField] private Transform headCamera;

    [SerializeField] private float verticalOffset = 0f;

    private void LateUpdate()
    {
        if (headCamera == null) return;
        transform.position = headCamera.position + Vector3.up * verticalOffset;
        Vector3 flatForward = Vector3.ProjectOnPlane(headCamera.forward, Vector3.up);
        if (flatForward.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(flatForward.normalized, Vector3.up);
        }
    }
}
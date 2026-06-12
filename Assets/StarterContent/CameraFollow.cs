using UnityEngine;

public class CameraFollowRotation : MonoBehaviour
{
    public Transform target;

    public Vector3 offset = new Vector3(0f, 12f, -8f);

    public float moveSmooth = 5f;
    public float rotateSmooth = 5f;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition =
            target.position +
            target.rotation * offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            moveSmooth * Time.deltaTime
        );

        Quaternion desiredRotation =
            Quaternion.Euler(
                45f,                     // camera tilt
                target.eulerAngles.y,    // follow car heading
                0f
            );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            rotateSmooth * Time.deltaTime
        );
    }
}
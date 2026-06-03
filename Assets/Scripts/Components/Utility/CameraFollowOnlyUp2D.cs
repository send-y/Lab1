using UnityEngine;

/// <summary>
/// Follows a target only upward. Useful for Doodle Jump style games.
/// </summary>
public class CameraFollowOnlyUp2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f);

    private float highestY;

    private void Start()
    {
        highestY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float targetY = target.position.y + offset.y;
        if (targetY > highestY)
        {
            highestY = targetY;
        }

        Vector3 desiredPosition = new Vector3(offset.x, highestY, offset.z);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }

    public void ResetCamera()
    {
        if (target == null)
        {
            highestY = transform.position.y;
            return;
        }

        highestY = target.position.y + offset.y;
        transform.position = new Vector3(offset.x, highestY, offset.z);
    }
}

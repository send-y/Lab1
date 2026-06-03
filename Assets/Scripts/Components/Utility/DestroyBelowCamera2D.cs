using UnityEngine;

/// <summary>
/// Destroys an object only when it falls below the camera view.
/// Useful for Doodle Jump style platforms.
/// </summary>
public class DestroyBelowCamera2D : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float extraDistance = 2f;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (targetCamera == null) return;

        float bottomY = targetCamera.transform.position.y - targetCamera.orthographicSize - extraDistance;
        if (transform.position.y < bottomY)
        {
            Destroy(gameObject);
        }
    }
}


using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Camera Follow")]
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Maze")]
    [SerializeField] private SpriteRenderer mazeWalls;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null || mazeWalls == null || cam == null)
            return;

        Bounds bounds = mazeWalls.bounds;

        float cameraHeight = cam.orthographicSize;
        float cameraWidth = cameraHeight * cam.aspect;

        float minX = bounds.min.x + cameraWidth;
        float maxX = bounds.max.x - cameraWidth;

        float minY = bounds.min.y + cameraHeight;
        float maxY = bounds.max.y - cameraHeight;

        float x = minX > maxX
            ? bounds.center.x
            : Mathf.Clamp(target.position.x, minX, maxX);

        float y = minY > maxY
            ? bounds.center.y
            : Mathf.Clamp(target.position.y, minY, maxY);

        Vector3 destination = new Vector3(x, y, -10f);

        transform.position = Vector3.Lerp(
            transform.position,
            destination,
            smoothSpeed * Time.deltaTime
        );
    }
}

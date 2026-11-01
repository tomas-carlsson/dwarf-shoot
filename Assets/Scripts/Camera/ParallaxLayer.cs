
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField][Range(0f, 1f)] private float parallaxEffect = 0.5f;
    [SerializeField] private Vector2 positionOffset;

    private float previousCameraX;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        previousCameraX = cameraTransform.position.x;
    }

    void LateUpdate()
    {
        float cameraMovement = cameraTransform.position.x - previousCameraX;

        startPosition.x += cameraMovement * parallaxEffect;

        transform.position = startPosition + (Vector3)positionOffset;

        previousCameraX = cameraTransform.position.x;
    }
}

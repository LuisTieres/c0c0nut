using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    private float targetZoom;
    private float originalZoom;
    private float zoomInAmount = 0.4f;
    private float velocity = 0f;
    private float smoothTime = 0.25f;

    [SerializeField] private UnityEngine.Camera cam;

    void Start()
    {
        originalZoom = cam.orthographicSize;
        targetZoom = originalZoom;
    }

    void Update()
    {
        bool pressing = Input.GetMouseButton(0) || Input.touchCount > 0;

        if (pressing)
        {
            targetZoom = originalZoom - zoomInAmount;
        }
        else 
        {
            targetZoom = originalZoom;
        }

        cam.orthographicSize = Mathf.SmoothDamp(
            cam.orthographicSize,
            targetZoom,
            ref velocity,
            smoothTime
        );
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

// Attach this script to the 3D model root (child of ImageTarget)
// It enables touch-based rotate and pinch-to-zoom.
public class ARController : MonoBehaviour
{
    private float rotationSpeed = 0.2f;
    private float pinchZoomSpeed = 0.01f;
    private float minScale = 0.3f;
    private float maxScale = 3.0f;

    void Update()
    {
        // Single touch rotate
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                transform.Rotate(0f, -t.deltaPosition.x * rotationSpeed, 0f, Space.World);
            }
        }

        // Pinch to zoom
        if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);
            Vector2 prevT1 = t1.position - t1.deltaPosition;
            Vector2 prevT2 = t2.position - t2.deltaPosition;

            float prevMag = (prevT1 - prevT2).magnitude;
            float currentMag = (t1.position - t2.position).magnitude;
            float diff = currentMag - prevMag;

            float scale = transform.localScale.x + diff * pinchZoomSpeed;
            scale = Mathf.Clamp(scale, minScale, maxScale);
            transform.localScale = new Vector3(scale, scale, scale);
        }
    }
}

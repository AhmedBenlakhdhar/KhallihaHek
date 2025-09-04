using UnityEngine;
using UnityEngine.UI; // Required for UI components

public class PinchAndScaleUIImage : MonoBehaviour
{
    // The initial distance between the two fingers touching the screen.
    private float initialDistance;

    // The initial scale of the GameObject.
    private Vector3 initialScale;

    // A flag to check if the pinch has started.
    private bool isPinching = false;

    // Reference to the RectTransform of this UI element.
    private RectTransform rectTransform;

    private Vector2 maxSize;
    public Vector2 minSize;
    private float currentScale = 1f;
    [Range(0f, 1f)]
    public float pinchSpeed = 1f;

    void Start()
    {
        // Get the RectTransform component.
        rectTransform = GetComponent<RectTransform>();

        // Ensure we have an Image component, though we don't need to read from it.
        Image image = GetComponent<Image>();
        if (image == null)
        {
            Debug.LogError("This script requires a UI Image component.");
            return;
        }

        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);

        Vector2 canvasSize = rectTransform.parent.GetComponent<RectTransform>().sizeDelta;

        rectTransform.offsetMin = new Vector2(-canvasSize.x / 2, -canvasSize.y / 2);
        rectTransform.offsetMax = new Vector2( canvasSize.x / 2,  canvasSize.y / 2);

        maxSize = rectTransform.sizeDelta;
    }

    void Update()
    {
        // Check if there are exactly two touches on the screen.
        if (Input.touchCount == 2)
        {
            // Get the two touches.
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            // If this is the beginning of the pinch gesture.
            if (touchZero.phase == TouchPhase.Began || touchOne.phase == TouchPhase.Began)
            {
                // Store the initial distance between the touches and the initial scale of the object.
                initialDistance = Vector2.Distance(touchZero.position, touchOne.position);
                initialScale = rectTransform.localScale;
                isPinching = true;
            }
            // If the pinch gesture is ongoing.
            else if (isPinching && (touchZero.phase == TouchPhase.Moved || touchOne.phase == TouchPhase.Moved))
            {
                // Calculate the current distance between the touches.
                float currentDistance = Vector2.Distance(touchZero.position, touchOne.position);

                // If the initial distance is not zero, to avoid division by zero.
                if (initialDistance > 0)
                {
                    // Calculate the scale factor based on the change in distance.
                    float scaleFactor = currentDistance / initialDistance;
                    scaleFactor = (scaleFactor - 1) * pinchSpeed + 1;
                    currentScale *= scaleFactor;
                    currentScale = Mathf.Clamp(currentScale, 0.5f, 1f);
                    float lerpT = Mathf.InverseLerp(0.5f, 1f, currentScale);
                    rectTransform.sizeDelta = Vector2.Lerp(minSize, maxSize, lerpT);
                }
            }
        }
        else
        {
            // If there are not two touches, the pinch gesture has ended.
            isPinching = false;
        }
    }
}
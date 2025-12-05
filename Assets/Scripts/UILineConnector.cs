using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class UILineConnector : MonoBehaviour
{
    public RectTransform start;
    public RectTransform end;
    public Color color = Color.black;
    public float thickness = 3f;

    private Image lineImage;
    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        
        // Create or get the Image component for rendering the line
        lineImage = gameObject.AddComponent<Image>();
        lineImage.color = color;
    }

    void Update()
    {
        UpdatePosition();
    }

    public void UpdatePosition()
    {
        if (start == null || end == null || rectTransform == null)
            return;

        // Update line color if changed
        if (lineImage != null)
            lineImage.color = color;

        // Get positions of start and end in the parent's local space
        Vector2 startPos = start.anchoredPosition;
        Vector2 endPos = end.anchoredPosition;

        // Calculate the direction and distance
        Vector2 direction = endPos - startPos;
        float distance = direction.magnitude;

        // Position the line at the midpoint
        rectTransform.anchoredPosition = (startPos + endPos) / 2f;

        // Set the size of the line (width = thickness, height = distance)
        rectTransform.sizeDelta = new Vector2(thickness, distance);

        // Rotate the line to point from start to end
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rectTransform.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }
}

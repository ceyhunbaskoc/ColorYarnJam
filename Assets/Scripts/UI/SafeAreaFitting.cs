using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitting : MonoBehaviour
{
    private RectTransform safeAreaRect;
    private Rect lastSafeArea = new Rect(0, 0, 0, 0);

    void Awake()
    {
        safeAreaRect = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    void Update()
    {
        if (lastSafeArea != Screen.safeArea)
        {
            ApplySafeArea();
        }
    }

    void ApplySafeArea()
    {
        Rect currentSafeArea = Screen.safeArea;
        lastSafeArea = currentSafeArea;

        Vector2 anchorMin = currentSafeArea.position;
        Vector2 anchorMax = currentSafeArea.position + currentSafeArea.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        safeAreaRect.anchorMin = anchorMin;
        safeAreaRect.anchorMax = anchorMax;
    }
}
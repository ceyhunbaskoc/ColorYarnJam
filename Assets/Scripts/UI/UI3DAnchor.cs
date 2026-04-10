using UnityEngine;

[ExecuteInEditMode] // Bu sihirli satır, oyunu başlatmadan Unity ekranında telefon boyutunu değiştirirken anında sonucu görmeni sağlar!
public class UI3DAnchor : MonoBehaviour
{
    [Header("Settings")]
    public Camera mainCamera;
    
    public float distanceFromCamera = 15f;

    [Range(0f, 1f)] 
    public float viewportY = 0.1f;

    [Header("Background Scaling")]
    public Transform backgroundPano;
    
    public float overscanPadding = 1f;

    private void Update()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null) return;

        Vector3 worldPos = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, viewportY, distanceFromCamera));
        
        transform.position = worldPos;
        
        transform.rotation = mainCamera.transform.rotation;

        if (backgroundPano != null)
        {
            Vector3 leftEdge = mainCamera.ViewportToWorldPoint(new Vector3(0f, viewportY, distanceFromCamera));
            Vector3 rightEdge = mainCamera.ViewportToWorldPoint(new Vector3(1f, viewportY, distanceFromCamera));

            float screenWidthInWorld = Vector3.Distance(leftEdge, rightEdge);

            Vector3 currentScale = backgroundPano.localScale;
            backgroundPano.localScale = new Vector3(screenWidthInWorld + overscanPadding, currentScale.y, currentScale.z);
        }
    }
}
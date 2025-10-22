using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public class AspectRatioEnforcer : MonoBehaviour
{
    // Hedef oran (örnek: 1080x1920)
    public float targetAspect = 9f / 16f;

    // Eðer sahnede varsa otomatik CanvasScaler'ý bulacak
    void Start()
    {
        Camera cam = GetComponent<Camera>();

        float windowAspect = (float)Screen.width / Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        // ?? 1) Kamerayý orantýlý þekilde ortala
        if (scaleHeight < 1.0f)
        {
            // Ekran dar ? siyah barlar üst-alt
            Rect rect = cam.rect;
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
            cam.rect = rect;
        }
        else
        {
            // Ekran geniþ ? siyah barlar sað-sol
            float scaleWidth = 1.0f / scaleHeight;
            Rect rect = cam.rect;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
            cam.rect = rect;
        }

        // ?? 2) CanvasScaler'ý bulup sabitle (varsa)
        CanvasScaler scaler = FindObjectOfType<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 1f; // yüksekliði öncelikli al (dikey oyun)
        }
    }
}

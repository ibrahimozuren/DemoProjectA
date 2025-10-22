using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BoardPainter3D : MonoBehaviour
{
    [Header("Board & Material")]
    public Renderer whitePartRenderer; // Beyaz kýsmýn renderer'ý
    public int textureSize = 512;
    public Color32 baseColor = Color.white;

    [Header("Brush Settings")]
    public float minBrushSize = 0.01f;
    public float maxBrushSize = 0.08f;
    private float brushSize = 0.05f;
    private Color brushColor = Color.red; //baþlangýç rengi
    public float brushSpacing = 0.005f; // Boya düþme aralýðý (küçüldükçe daha sýk boyar)

    [Header("UI Elements")]
    public Button redButton;
    public Button yellowButton;
    public Button blueButton;
    public Text percentageText;
    public RectTransform barImage; // Slider bar Image
    public RectTransform handleButton; // Slider üstündeki buton

    [Header("Handle Movement")]
    public float handleMinX = -300f;
    public float handleMaxX = 300f;

    private Texture2D paintTexture;
    private Camera mainCam;
    private Button currentSelectedButton;
    public float selectedScale = 1.2f;

    private bool isPainting = false;
    private Vector2 lastUV = Vector2.zero;
    private bool hasLastUV = false;

    void Start()
    {
        mainCam = Camera.main;

        //Yeni texture
        paintTexture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        ClearTexture();

        // material atama
        whitePartRenderer.material.mainTexture = paintTexture;

        // butonlarý baðlama
        redButton.onClick.AddListener(() => SelectColor(redButton, Color.red));
        yellowButton.onClick.AddListener(() => SelectColor(yellowButton, Color.yellow));
        blueButton.onClick.AddListener(() => SelectColor(blueButton, Color.blue));

        SelectColor(redButton, Color.red);
    }

    void Update()
    {
        HandleSliderMovement(); //toggle kaydýrma

        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()) // boyama için basmayý algýlama
        {
            if (TryPaint(true))
                isPainting = true;
        }
        else if (Input.GetMouseButton(0) && isPainting)
        {
            TryPaint(false);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isPainting = false;
            hasLastUV = false;
        }
    }

    bool TryPaint(bool firstStroke) // rendererda boyama iþlemi
    {
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject == whitePartRenderer.gameObject)
            {
                Vector2 uv = hit.textureCoord;
                int x = (int)(uv.x * textureSize);
                int y = (int)(uv.y * textureSize);

                if (firstStroke || !hasLastUV)
                {
                    PaintCircle(x, y);
                    hasLastUV = true;
                    lastUV = uv;
                }
                else
                {
                    // Aradaki mesafeye göre çizgi çek  boþluklarý doldur
                    float dist = Vector2.Distance(lastUV, uv);
                    int steps = Mathf.CeilToInt(dist / brushSpacing);
                    for (int i = 0; i <= steps; i++)
                    {
                        float t = i / (float)steps;
                        Vector2 lerpedUV = Vector2.Lerp(lastUV, uv, t);
                        int lx = (int)(lerpedUV.x * textureSize);
                        int ly = (int)(lerpedUV.y * textureSize);
                        PaintCircle(lx, ly);
                    }
                    lastUV = uv;
                }

                paintTexture.Apply();
                UpdatePaintPercentage();
                return true;
            }
        }
        return false;
    }

    void PaintCircle(int cx, int cy) //her basmada paint circle ayarlama
    {
        int rad = Mathf.CeilToInt(brushSize * textureSize);
        for (int x = -rad; x <= rad; x++)
        {
            for (int y = -rad; y <= rad; y++)
            {
                if (x * x + y * y <= rad * rad)
                {
                    int px = cx + x;
                    int py = cy + y;
                    if (px >= 0 && px < textureSize && py >= 0 && py < textureSize)
                    {
                        paintTexture.SetPixel(px, py, brushColor);
                    }
                }
            }
        }
    }

    void ClearTexture()
    {
        Color[] cols = new Color[textureSize * textureSize];
        for (int i = 0; i < cols.Length; i++) cols[i] = baseColor;
        paintTexture.SetPixels(cols);
        paintTexture.Apply();
    }

    void UpdatePaintPercentage()
    {
        Color[] pixels = paintTexture.GetPixels();
        int painted = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (!ApproximatelyEqual(pixels[i], baseColor))
                painted++;
        }
        float percent = (float)painted / pixels.Length * 100f;

        
        percentageText.text = Mathf.FloorToInt(percent) + "%";
    }

    bool ApproximatelyEqual(Color a, Color b)
    {
        return Mathf.Abs(a.r - b.r) < 0.05f &&
               Mathf.Abs(a.g - b.g) < 0.05f &&
               Mathf.Abs(a.b - b.b) < 0.05f;
    }

    void HandleSliderMovement()
    {
        if (Input.GetMouseButton(0) && RectTransformUtility.RectangleContainsScreenPoint(barImage, Input.mousePosition))
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(barImage, Input.mousePosition, null, out localPoint);

            float clampedX = Mathf.Clamp(localPoint.x, handleMinX, handleMaxX);
            handleButton.anchoredPosition = new Vector2(clampedX, handleButton.anchoredPosition.y);

            float t = Mathf.InverseLerp(handleMinX, handleMaxX, clampedX);
            brushSize = Mathf.Lerp(minBrushSize, maxBrushSize, t);
        }
    }

    void SelectColor(Button button, Color color)
    {
        brushColor = color;

        if (currentSelectedButton != null && currentSelectedButton != button)
            currentSelectedButton.transform.localScale = Vector3.one;

        button.transform.localScale = Vector3.one * selectedScale;
        currentSelectedButton = button;
    }
}

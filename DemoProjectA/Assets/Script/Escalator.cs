using UnityEngine;

public class Escalator : MonoBehaviour
{
    public GameObject stepPrefab;
    public int stepCount = 19;
    public float stepSpacing = 0.32f;
    public float stepLength = 0.38f;
    public float speed = 6f;
    public bool moveUp = true; // true: yukarý, false: aþaðý

    private GameObject[] steps;
    private float totalY;
    private float totalX;

    void Start()
    {
        steps = new GameObject[stepCount];
        totalY = stepCount * stepSpacing;
        totalX = stepCount * stepLength;

        for (int i = 0; i < stepCount; i++)
        {
            GameObject step = Instantiate(stepPrefab, transform);
            steps[i] = step;
        }
    }

    void Update() // loop ile yürüyen merdiven görüntüsü
    {
        // yönü belirle (-1 veya 1)
        float direction = moveUp ? 1f : -1f;

        // zamanla artan hareket (yön dahil)
        float distance = (Time.time * speed * direction) % stepCount;

        // negatif mod düzeltmesi
        if (distance < 0)
            distance += stepCount;

        for (int i = 0; i < stepCount; i++)
        {
            float offset = (i + distance) % stepCount;
            float x = offset * stepLength;
            float y = offset * stepSpacing;

            steps[i].transform.localPosition = new Vector3(x, y, 0f);
        }
    }
}

using UnityEngine;

public class ArrowFloat : MonoBehaviour
{
    public float floatAmplitude = 0.3f;  
    public float floatSpeed = 5f;        

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        // Sinüs dalgasýyla yukarý-aþaðý hareket
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);
    }
}


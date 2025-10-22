using System.Collections;
using UnityEngine;

public class MoneyJump : MonoBehaviour
{
    private float duration = 0.5f;
    private Vector3 startPos;
    private Vector3 randomOffset;

    void Start()
    {
        startPos = transform.position;

        // Rastgele saçýlma yönü 
        randomOffset = new Vector3(
            Random.Range(-0.4f, 0.4f),
            Random.Range(1.4f, 1.8f),
            Random.Range(-0.4f, 0.4f)
        );

        StartCoroutine(DoJump());
    }

    IEnumerator DoJump()
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Yukarý zýplama ve düþüþ (parabolik)
            Vector3 pos = startPos + randomOffset * (4f * t * (1 - t));
            transform.position = pos;

            yield return null;
        }

        // Bitince yok et
        Destroy(gameObject);
    }
}

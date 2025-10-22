using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoneyCollect : MonoBehaviour
{
    public Transform player;                  
    public float jumpDuration = 0.3f;        
    public float jumpHeight = 2f;             

    [Header("UI Elemanlarý")]
    public Text legacyText;                   
    public Image image1;
    public Image image2;
    public Text legacyText2;                  
    public GameObject objectToActivate;       
    public Collider disableCollider;
    public GameObject objectToActivate1;
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        StartCoroutine(CollectAllCoins());
    }

    private IEnumerator CollectAllCoins() // bütün iþlemlerin bitmesini bekleyip gerekli enable-disable ayaralarýný yapma, para textini ayarlama
    {
        // Sahnedeki tüm paralarý bul
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Money");
        if (coins.Length == 0)
        {
            Debug.LogWarning("Hiç para bulunamadý (tag: Money).");
            yield break;
        }

        List<Coroutine> jumpCoroutines = new List<Coroutine>();

        foreach (GameObject coin in coins)
        {
            if (coin != null)
                jumpCoroutines.Add(StartCoroutine(JumpToPlayer(coin)));
        }

        // Tüm zýplamalarýn bitmesini bekle
        foreach (Coroutine c in jumpCoroutines)
            yield return c;

        // Paralar bittiðinde UI güncelle
        if (legacyText != null)
            legacyText.text = "120";

        SetAlpha(image1, 250);
        SetAlpha(image2, 250);
        SetAlpha(legacyText2, 250);

        if (objectToActivate != null)
            objectToActivate.SetActive(true);

        if (objectToActivate1 != null)
            objectToActivate1.SetActive(true);


        if (disableCollider != null)
            disableCollider.enabled = false;

    }

    private IEnumerator JumpToPlayer(GameObject coin) // paralarýn karaktere gelip kaybolmasý
    {
        Vector3 start = coin.transform.position;
        Vector3 end = player.position + Vector3.up * 1.5f; // Karakterin biraz üstü

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / jumpDuration;

            // Parabolik zýplama
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * jumpHeight;

            coin.transform.position = pos;
            yield return null;
        }

        Destroy(coin);
    }

    private void SetAlpha(Graphic g, float alpha) //silikten tam renge dönme ayarý
    {
        if (g == null) return;

        Color c = g.color;
        c.a = alpha / 255f;
        g.color = c;
    }
}

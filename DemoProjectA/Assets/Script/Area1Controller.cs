using System.Collections;
using UnityEngine;
using UnityEngine.UI; 

public class Area1Controller : MonoBehaviour
{
    [Header("Money flow")]
    public Transform playerTransform;
    public GameObject moneyPrefab;
    public int totalMoney = 50;
    public float spawnInterval = 0.03f;
    public int moneyPerSpawn = 1;
    public bool playerInside = false;

    [Header("Player Money UI")]
    public Text playerMoneyUI; // ekran canvasýndaki UI
    public int playerMoney = 50; 

    [Header("Area2 and Floor2 activation")]
    public GameObject floor2Objects;
    public float popDuration = 1f;
    public Vector3 popStartScale = Vector3.zero;
    public Vector3 popEndScale = Vector3.one;
    public GameObject area2Trigger;
    public GameObject area2Image;

    [Header("Camera")]
    public SimpleCameraMover cameraMover;
    public Transform cameraTarget;

    [Header("UI")]
    public Text moneyUI; // yerdeki UI

    private int remainingMoney;
    private Coroutine spawnCoroutine;

    void Start()
    {
        remainingMoney = totalMoney;
        if (floor2Objects != null) floor2Objects.SetActive(false);
        if (moneyUI != null) moneyUI.text = remainingMoney.ToString();
        if (playerMoneyUI != null)
            playerMoneyUI.text = playerMoney.ToString();

    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playerInside) return;

        playerInside = true;
        spawnCoroutine = StartCoroutine(SpawnMoneyRoutine());
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!playerInside) return;

        playerInside = false;

        // Eðer coroutine hâlâ çalýþýyorsa durdur
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    IEnumerator SpawnMoneyRoutine()
    {
        while (remainingMoney > 0)
        {
            // Player’ýn kafasýnýn biraz üstünde spawnla
            Vector3 spawnPos = playerTransform.position + Vector3.up * 1.2f;
            Instantiate(moneyPrefab, spawnPos, Quaternion.identity);

            // para azaltma ve geçiþ
            remainingMoney -= moneyPerSpawn;
            if (remainingMoney < 0) remainingMoney = 0;

            if (moneyUI != null)
                moneyUI.text = remainingMoney.ToString();

            playerMoney -= moneyPerSpawn;
            if (playerMoney < 0) playerMoney = 0;

            if (playerMoneyUI != null)
                playerMoneyUI.text = playerMoney.ToString();


            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitForSeconds(0.1f);
        StartCoroutine(ActivateFloor2());
    }

    IEnumerator ActivateFloor2() // Floor2 pop efekti ve gerekli diasble'lar
    {
        if (floor2Objects == null)
        {
            OnFloor2Activated();
            yield break;
        }
        OnFloor2Activated();
        yield return new WaitForSeconds(0.3f);
        floor2Objects.SetActive(true);
        Transform t = floor2Objects.transform;
        Vector3 start = popStartScale;
        Vector3 end = popEndScale;
        float elapsed = 0f;
        float dur = Mathf.Max(0.001f, popDuration);

        t.localScale = start;

        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            float p = elapsed / dur;
            p = p * p * (3f - 2f * p); // smoothstep easing
            t.localScale = Vector3.LerpUnclamped(start, end, p);
            yield return null;
        }
        t.localScale = end;

        yield return new WaitForSeconds(2f);

        Destroy(GameObject.Find("Area1"));
        area2Trigger.SetActive(true);
        area2Image.GetComponent<UnityEngine.UI.Image>().color = Color.green;

    }

    void OnFloor2Activated() //kamera
    {
        if (cameraMover != null && cameraTarget != null)
        {
            // Takip scriptini geçici kapat
            CameraFollow follow = cameraMover.GetComponent<CameraFollow>();
            if (follow != null)
                follow.enabled = false;

            // Kamera hareketi bitince geri dönüþü ayarla
            cameraMover.OnMoveCompleted = () =>
            {
                StartCoroutine(ReturnCameraAfterDelay(follow, 0.1f)); 
            };

            // Hedefe yumuþak geçiþ baþlat
            cameraMover.MoveTo(cameraTarget.position, 1.65f);
        }

        Debug.Log("Area1 tamamlandý: floor2 aktif oldu.");
    }

    IEnumerator ReturnCameraAfterDelay(CameraFollow follow, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (follow != null)
            follow.enabled = true;
    }



}

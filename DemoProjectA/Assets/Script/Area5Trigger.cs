using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Area5Trigger : MonoBehaviour
{
    [Header("Passengers (5)")]
    public GameObject[] passengers;
    public Transform targetPoint;
    public float moveSpeed = 8f;

    [Header("Money (10 drop points)")]
    public GameObject moneyPrefab;
    public Transform[] moneyDropPoints;

    [Header("Jump Settings")]
    public float jumpHeight = 2f;
    public float jumpDuration = 0.6f;
    public float moneyYRotationDeg = 20f;

    [Header("After All Passengers Gone")]
    public GameObject movingObject;          
    public float moveDistance = -50f;
    public float moveSpeedAfter = 200f;      
    public Collider disableCollider;         
    public Image targetImage;                
    public Collider enableCollider;          

    private bool triggered = false;
    private int passengersCompleted = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        if (passengers == null || passengers.Length == 0)
        {
            Debug.LogError("Passengers dizisi boþ!");
            return;
        }
        if (targetPoint == null)
        {
            Debug.LogError("TargetPoint atanmadý!");
            return;
        }
        if (moneyPrefab == null)
        {
            Debug.LogError("Money prefab atanmadý!");
            return;
        }
        if (moneyDropPoints == null || moneyDropPoints.Length < passengers.Length * 2)
        {
            Debug.LogError($"MoneyDropPoints eksik! En az {passengers.Length * 2} gerekli.");
            return;
        }

        triggered = true;
        StartCoroutine(StartPassengerSequence());
    }

    private IEnumerator StartPassengerSequence() // target pointe ilerleme
    {
        Coroutine[] moveCoroutines = new Coroutine[passengers.Length];

        for (int i = 0; i < passengers.Length; i++)
        {
            GameObject p = passengers[i];
            if (p != null)
            {
                // Animator varsa koþma animasyonu baþlasýn
                Animator anim = p.GetComponentInChildren<Animator>();
                if (anim != null)
                    anim.SetBool("cIsRunning", true);

                moveCoroutines[i] = StartCoroutine(MovePassengerAndDrop(p, i));
            }
        }

        // tüm yolcular bitene kadar bekle
        foreach (var c in moveCoroutines)
        {
            if (c != null) yield return c;
        }

        // Hepsi bittiðinde ek iþlemler
        yield return OnAllPassengersGone();
    }

    private IEnumerator MovePassengerAndDrop(GameObject passenger, int index)
    {
        if (passenger == null) yield break;

        Vector3 start = passenger.transform.position;
        Vector3 end = targetPoint.position;
        float dist = Vector3.Distance(start, end);
        float duration = dist / moveSpeed;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            passenger.transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        // Hedefe varýnca paralarý zýplat
        yield return SpawnTwoJumpingMoney(index, passenger.transform.position);

        // Son anda yok olmadan önce koþma kapat
        Animator anim = passenger.GetComponent<Animator>();
        if (anim != null)
            anim.SetBool("cIsRunning", false);

        // Yok et
        Destroy(passenger);
        passengersCompleted++;
    }

    private IEnumerator SpawnTwoJumpingMoney(int passengerIndex, Vector3 startPos) //paralarý gerektiði þekilde spawn ediyo
    {
        int baseIdx = passengerIndex * 2;

        for (int k = 0; k < 2; k++)
        {
            int dropIdx = baseIdx + k;
            if (dropIdx >= moneyDropPoints.Length) continue;
            Transform dropTarget = moneyDropPoints[dropIdx];
            if (dropTarget == null) continue;

            Vector3 spawnPos = startPos + Vector3.up * 1.5f;
            Quaternion rot = Quaternion.Euler(0f, moneyYRotationDeg, 0f);

            GameObject money = Instantiate(moneyPrefab, spawnPos, rot);
            Rigidbody rb = money.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            StartCoroutine(JumpToTarget(money.transform, dropTarget.position, jumpHeight, jumpDuration));
        }

        yield return null;
    }

    private IEnumerator JumpToTarget(Transform obj, Vector3 targetPos, float height, float duration) //paralar yerlerine doðru hareket ediyo
    {
        Vector3 startPos = obj.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float yOffset = 4 * height * t * (1 - t);
            Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
            pos.y += yOffset;
            obj.position = pos;
            yield return null;
        }

        obj.position = targetPos;
    }

    private IEnumerator OnAllPassengersGone()  // Tüm yolcular bitince yapýlacak iþlemler
    {
      

        if (movingObject != null)
        {
            Vector3 start = movingObject.transform.position;
            Vector3 target = start + new Vector3(0f, 0f, moveDistance);
            float dist = Mathf.Abs(moveDistance);
            float duration = dist / moveSpeedAfter;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                movingObject.transform.position = Vector3.Lerp(start, target, t);
                yield return null;
            }

            
            Destroy(movingObject);
        }

        
        if (disableCollider != null)
            disableCollider.enabled = false;

        
        if (targetImage != null)
            targetImage.color = Color.white;

        
        if (enableCollider != null)
            enableCollider.enabled = true;
    }
}

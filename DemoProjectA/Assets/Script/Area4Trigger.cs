using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Area4Trigger : MonoBehaviour
{
    [Header("Stacked Luggages (Bottom to Top)")]
    public List<Transform> stackedBaggages; // 0 = en altta

    [Header("UI & Object References")]
    public Collider colliderToDisable;
    public GameObject objectToEnable;
    public Image imageToWhite;
    public Image imageToGreen;

    [Header("Stack Settings")]
    public Transform machineStackPoint;      // Valizlerin dizildiði referans nokta
    public float baggageHeight = 0.4f;       // Y ekseni aralýðý (üst üste mesafe)

    [Header("Slide & Stack Settings")]
    public float slideDistance = 5f;
    public float slideSpeed = 30f;

    [Header("Machine Jump Settings")]
    public Transform machinePlatformPoint;   // Valizin düþtüðü konum
    public Transform machineObject;          // Yukarý aþaðý zýplayacak alet objesi
    public float dropHeight = 5f;
    public float dropDuration = 0.2f;
    public float machineJumpHeight = 12f;
    public float machineJumpDuration = 0.2f;

    [Header("Car Settings")]
    public Transform carLoadPoint;           // Arabanýn yükleme noktasý (en alt valiz konumu)
    public Transform car;                    // Araba objesi
    public float carMoveDistance = 30f;
    public float carMoveSpeed = 20f;

    private bool isSequenceRunning = false;
    private List<Transform> loadedBaggages = new List<Transform>(); // Arabadaki valizler

    private void OnTriggerEnter(Collider other)
    {
        if (isSequenceRunning) return;
        if (!other.CompareTag("Player")) return;

        isSequenceRunning = true;
        StartCoroutine(ProcessAllLuggages());
    }

    private IEnumerator ProcessAllLuggages() //valiz kayma ve stack sistemi deðiþikliði
    {
        while (stackedBaggages.Count > 0)
        {
            Transform currentBag = stackedBaggages[0];
            stackedBaggages.RemoveAt(0);

            RearrangeRemainingStack();

            yield return StartCoroutine(SlideLuggage(currentBag));
            yield return StartCoroutine(DropToMachine(currentBag));
            yield return StartCoroutine(MachineSmallJump(currentBag));
            yield return StartCoroutine(JumpToCar(currentBag));

            yield return new WaitForSeconds(0.2f);
        }

        yield return StartCoroutine(MoveCar());

        Debug.Log("? Area4 süreci tamamlandý!");
    }

    private IEnumerator SlideLuggage(Transform luggage)
    {
        Vector3 targetPos = luggage.position + new Vector3(slideDistance, 0, 0);

        while (Vector3.Distance(luggage.position, targetPos) > 0.05f)
        {
            luggage.position = Vector3.MoveTowards(
                luggage.position, targetPos, slideSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private IEnumerator DropToMachine(Transform luggage) // valizin xryaden fýrlatma rampasýna geçiþi
    {
        Vector3 startPos = luggage.position;
        Vector3 targetPos = machinePlatformPoint.position;
        Vector3 peak = targetPos + Vector3.up * dropHeight;

        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime / dropDuration;
            Vector3 a = Vector3.Lerp(startPos, peak, t);
            Vector3 b = Vector3.Lerp(peak, targetPos, t);
            luggage.position = Vector3.Lerp(a, b, t);
            yield return null;
        }
    }

    private IEnumerator MachineSmallJump(Transform luggage)
    {
        Vector3 startLuggage = luggage.position;
        Vector3 upLuggage = startLuggage + Vector3.up * machineJumpHeight;

        Vector3 startMachine = machineObject.position;
        Vector3 upMachine = startMachine + Vector3.up * (machineJumpHeight * 0.5f);

        float t = 0;

        // 1 Makine ve valiz birlikte yukarý kalkýyor
        while (t < 1f)
        {
            t += Time.deltaTime / (machineJumpDuration * 0.6f);
            float curve = Mathf.Sin(t * Mathf.PI * 0.5f); // Yumuþak çýkýþ

            machineObject.position = Vector3.Lerp(startMachine, upMachine, curve);
            luggage.position = Vector3.Lerp(startLuggage, upLuggage, curve);
            yield return null;
        }

        // 2 Valiz arabaya zýplamaya baþlarken, makine aþaðý iniyor
        float downT = 0;
        while (downT < 1f)
        {
            downT += Time.deltaTime / (machineJumpDuration * 0.4f);
            float curve = Mathf.Sin(downT * Mathf.PI * 0.5f); // Yumuþak iniþ

            machineObject.position = Vector3.Lerp(upMachine, startMachine, curve);
            yield return null;
        }
    }


    private IEnumerator JumpToCar(Transform luggage)
    {
        Vector3 startPos = luggage.position;

        // Araba üzerinde yeni stack noktasý
        Vector3 targetPos = carLoadPoint.position + Vector3.up * (loadedBaggages.Count * baggageHeight);
        Vector3 peak = (startPos + targetPos) / 2 + Vector3.up * 2f;

        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.2f;
            Vector3 a = Vector3.Lerp(startPos, peak, t);
            Vector3 b = Vector3.Lerp(peak, targetPos, t);
            luggage.position = Vector3.Lerp(a, b, t);
            yield return null;
        }

        // Arabaya child yap ki birlikte hareket etsin
        luggage.SetParent(car);
        loadedBaggages.Add(luggage);
    }

    private void RearrangeRemainingStack()
    {
        for (int i = 0; i < stackedBaggages.Count; i++)
        {
            Vector3 targetPos = machineStackPoint.position + Vector3.up * (i * baggageHeight);
            StartCoroutine(MoveSmooth(stackedBaggages[i], targetPos, 0.25f));
        }
    }

    private IEnumerator MoveSmooth(Transform obj, Vector3 target, float duration)
    {
        Vector3 start = obj.position;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / duration;
            obj.position = Vector3.Lerp(start, target, t);
            yield return null;
        }
    }

    private IEnumerator MoveCar()
    {
        Vector3 start = car.position;
        Vector3 target = start + new Vector3(0, 0, -carMoveDistance);

        // Gidiþ
        while (Vector3.Distance(car.position, target) > 0.1f)
        {
            car.position = Vector3.MoveTowards(car.position, target, carMoveSpeed * Time.deltaTime);
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        // Arabadaki tüm valizleri temizle (uçak yükleme efekti)
        foreach (var bag in loadedBaggages)
            Destroy(bag.gameObject);

        loadedBaggages.Clear();

        if (colliderToDisable != null) colliderToDisable.enabled = false;
        if (objectToEnable != null) objectToEnable.SetActive(true);
        if (imageToWhite != null) imageToWhite.color = Color.white;
        if (imageToGreen != null) imageToGreen.color = Color.green;

        // Geri dönüþ
        while (Vector3.Distance(car.position, start) > 0.1f)
        {
            car.position = Vector3.MoveTowards(car.position, start, carMoveSpeed * Time.deltaTime);
            yield return null;
        }
    }
}

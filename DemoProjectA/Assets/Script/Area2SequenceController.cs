using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Area2SequenceController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator playerAnimator;
    public Transform playerArmPoint;

    [Header("UI & Object References")]
    public Collider colliderToDisable;
    public GameObject objectToEnable;
    public Image imageToWhite;
    public Image imageToGreen;

    private int baggageGivenCount = 0;

    [Header("Passengers")]
    public List<Transform> passengers = new List<Transform>();
    public List<Animator> passengerAnimators = new List<Animator>();
    public List<Transform> baggages = new List<Transform>();

    [Header("Waypoints")]
    public Transform givePoint;
    public Transform point1;
    public Transform point2;
    public Transform point3;
    public Transform point4;
    public Transform exitPoint;

    [Header("Settings")]
    public float rotationSpeed = 10f;
    public float stopDistance = 0.1f;
    public float baggageStackHeight = 0.4f;
    public float baggageTransferDuration = 0.1f;

    private bool sequenceStarted = false;
    private List<Vector3> finalPositions = new List<Vector3>();

    private void Start()
    {
        // Çýkýþ noktasý sýralý pozisyonlarý
        for (int i = 0; i < passengers.Count; i++)
        {
            Vector3 pos = exitPoint.position + new Vector3(0, 0, i * 2f);
            finalPositions.Add(pos);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (sequenceStarted) return;
        if (!other.CompareTag("Player")) return;

        sequenceStarted = true;
        StartCoroutine(SequenceRoutine());
    }

    private IEnumerator SequenceRoutine()
    {
        // Her yolcu için ayrý coroutine baþlat
        for (int i = 0; i < passengers.Count; i++)
        {
            StartCoroutine(PassengerRoutine(i));
        }

        Debug.Log("?? Tüm yolcular ayný anda hareket etmeye baþladý!");
        yield break;
    }

    private IEnumerator PassengerRoutine(int i)
    {
        Transform p = passengers[i];
        Animator anim = passengerAnimators[i];
        Transform baggage = baggages[i];

        // GivePoint’e git
        anim.SetBool("cIsRunning", true);
        yield return StartCoroutine(MoveToPoint(p, anim, givePoint.position, 8f));

        //  Valizi býrakma 
        anim.SetBool("cIsRunning", false);
        yield return StartCoroutine(GiveBaggage(p, anim, baggage, i));

        // Point1  Point2 
        anim.SetBool("cIsRunning", true);
        yield return StartCoroutine(MoveToPoint(p, anim, point1.position, 8f));
        yield return StartCoroutine(MoveToPoint(p, anim, point2.position, 8f));

        // Point2 Point3
        anim.SetBool("cIsRunning", false);
        yield return new WaitForSeconds(0.05f); // küçük bekleme, geçiþi zorlar
        yield return StartCoroutine(MoveToPoint(p, anim, point3.position, 3f));

        // Point3,4,ExitPoint
        anim.SetBool("cIsRunning", true);
        yield return StartCoroutine(MoveToPoint(p, anim, point4.position, 8f));
        yield return StartCoroutine(MoveToPoint(p, anim, finalPositions[i], 8f));

        // Son pozisyonda idle’a geç
        anim.SetBool("cIsRunning", false);
    }


    private IEnumerator MoveToPoint(Transform passenger, Animator anim, Vector3 target, float speed)
    {
        while (Vector3.Distance(passenger.position, target) > stopDistance)
        {
            passenger.position = Vector3.MoveTowards(passenger.position, target, speed * Time.deltaTime);
            Vector3 dir = target - passenger.position;
            dir.y = 0f; // Y eksenindeki eðimi sýfýrla

            if (dir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir); // Yalnýzca yatay düzlem
                passenger.rotation = Quaternion.Slerp(passenger.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }


            yield return null;
        }
    }

    private IEnumerator GiveBaggage(Transform passenger, Animator anim, Transform baggage, int index)
    {
        // Passenger valizli idle valizsiz idle geçiþi
        anim.SetBool("cHasNoBaggage", true);
        anim.SetBool("cIsRunning", false);

        // Smooth geçiþ için konum ve rotasyon deðerleri
        Vector3 startPos = baggage.position;
        Quaternion startRot = baggage.rotation;
        Vector3 targetPos = playerArmPoint.position + Vector3.up * (index * baggageStackHeight);
        Quaternion targetRot = playerArmPoint.rotation;

        float t = 0;
        float duration = baggageTransferDuration;

        // Valiz parent’ýný deðiþtir
        baggage.SetParent(playerArmPoint);

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            baggage.position = Vector3.Lerp(startPos, targetPos, t);
            baggage.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }

        baggage.localPosition = Vector3.up * (index * baggageStackHeight);
        baggage.localRotation = Quaternion.identity;

        // Player valizli
        playerAnimator.SetBool("hasBaggage", true);

        yield return new WaitForSeconds(0.2f);

        // Kaç kiþi valiz verdiðini say
        baggageGivenCount++;

        // Tüm yolcular valiz býraktý, enable-disable
        if (baggageGivenCount >= passengers.Count)
        {
            Debug.Log(" Tüm valizler player’a ulaþtý!");

            if (colliderToDisable != null) colliderToDisable.enabled = false;
            if (objectToEnable != null) objectToEnable.SetActive(true);
            if (imageToWhite != null) imageToWhite.color = Color.white;
            if (imageToGreen != null) imageToGreen.color = Color.green;
        }

    }
}

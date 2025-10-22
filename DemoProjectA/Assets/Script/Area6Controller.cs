using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Area6Controller : MonoBehaviour
{
    [Header("Money Flow")]
    public Transform playerTransform;
    public GameObject moneyPrefab;
    public int totalMoney = 120;
    public float spawnInterval = 0.03f;
    public int moneyPerSpawn = 1;
    public bool playerInside = false;

    [Header("UI Texts")]
    public Text playerMoneyUI;
    public Text moneyUI;
    public int playerMoney = 120;

    [Header("Deactivate After Money Zero")]
    public Collider areaCollider;
    public GameObject objectToDeactivate;
    public GameObject textToDeactivate;

    [Header("Player & Joystick")]
    public PlayerMovement playerMovement;
    public GameObject dynamicJoystick;
    public Image joystickBG;
    public Image joystickHandle;

    [Header("Camera")]
    public Camera mainCamera;
    public CameraFollow cameraFollow;
    public Transform cameraTarget;
    public float cameraMoveDuration = 1.5f;

    [Header("Board Scene")]
    public Transform playerBoardTarget;
    public GameObject boardObject;
    public GameObject colorButtonsParent;
    public GameObject thicknessSlider;
    public GameObject paintProgressUI;

    private int remainingMoney;
    private Coroutine spawnCoroutine;

    void Start()
    {
        remainingMoney = totalMoney;
        if (moneyUI != null) moneyUI.text = remainingMoney.ToString();
        if (playerMoneyUI != null) playerMoneyUI.text = playerMoney.ToString();

        // Boyama sahnesi baþta kapalý
        if (boardObject != null) boardObject.SetActive(false);
        if (colorButtonsParent != null) colorButtonsParent.SetActive(false);
        if (thicknessSlider != null) thicknessSlider.SetActive(false);
        if (paintProgressUI != null) paintProgressUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)// area1 ile ayný mantýk para akýþý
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
            Vector3 spawnPos = playerTransform.position + Vector3.up * 1.2f;
            Instantiate(moneyPrefab, spawnPos, Quaternion.identity);

            remainingMoney -= moneyPerSpawn;
            if (remainingMoney < 0) remainingMoney = 0;
            if (moneyUI != null) moneyUI.text = remainingMoney.ToString();

            playerMoney -= moneyPerSpawn;
            if (playerMoney < 0) playerMoney = 0;
            if (playerMoneyUI != null) playerMoneyUI.text = playerMoney.ToString();

            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitForSeconds(0.2f);
        StartCoroutine(ActivatePaintingScene());
    }

    IEnumerator ActivatePaintingScene()
    {
        //  Collider ve objeleri kapat
        if (areaCollider != null) areaCollider.enabled = false;
        if (objectToDeactivate != null) objectToDeactivate.SetActive(false);
        if (textToDeactivate != null) textToDeactivate.SetActive(false);

        //  Player movement ve joystick disable
        if (playerMovement != null) playerMovement.enabled = false;
        if (dynamicJoystick != null) dynamicJoystick.SetActive(false);
        if (joystickBG != null) joystickBG.enabled = false;
        if (joystickHandle != null) joystickHandle.enabled = false;

        //  Kamera takibini kapat
        if (cameraFollow != null)
            cameraFollow.enabled = false;

        // Kamera yumuþak geçiþle boarda bakacak pozisyona ilerle
        Vector3 startPos = mainCamera.transform.position;
        Quaternion startRot = mainCamera.transform.rotation;
        Vector3 endPos = cameraTarget.position;
        Quaternion endRot = cameraTarget.rotation;

        float elapsed = 0f;
        bool halfwayActionsDone = false;

        while (elapsed < cameraMoveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / cameraMoveDuration);

            mainCamera.transform.position = Vector3.Lerp(startPos, endPos, t);
            mainCamera.transform.rotation = Quaternion.Slerp(startRot, endRot, t);

            // Kamera hareketinin ortasýnda bu olaylar gerçekleþsin
            if (!halfwayActionsDone && t >= 0.5f)
            {
                halfwayActionsDone = true;
                StartCoroutine(MidTransitionActions());
            }

            yield return null;
        }
    }

    IEnumerator MidTransitionActions()
    {
        // Player’ý board önüne getir ve rotasyonunu ayarla
        if (playerBoardTarget != null && playerTransform != null)
        {
            playerTransform.position = playerBoardTarget.position;
            playerTransform.rotation = playerBoardTarget.rotation;
        }

        // Board pop efekti
        if (boardObject != null)
        {
            boardObject.transform.localScale = Vector3.zero;
            boardObject.SetActive(true);

            float popT = 0f;
            while (popT < 1f)
            {
                popT += Time.deltaTime / 0.8f;
                float smooth = popT * popT * (3f - 2f * popT);
                boardObject.transform.localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one, smooth);
                yield return null;
            }
        }

        // UI elemanlarýný aktif et
        if (colorButtonsParent != null) colorButtonsParent.SetActive(true);
        if (thicknessSlider != null) thicknessSlider.SetActive(true);
        if (paintProgressUI != null) paintProgressUI.SetActive(true);
    }
}

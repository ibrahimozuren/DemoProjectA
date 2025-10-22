using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Area3Trigger : MonoBehaviour
{
    [Header("References")]
    public Area2SequenceController area2Controller;
    public Transform machineStackPoint;
    public Animator animator;

    [Header("Jump Curve")]
    public AnimationCurve jumpCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("UI & Object References")]
    public Collider colliderToDisable;
    public GameObject objectToEnable;
    public Image imageToWhite;
    public Image imageToGreen;

    [Header("Settings")]
    public float moveDuration = 0.1f;
    public float stackHeight = 0.4f;
    public float jumpHeight = 1.5f;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        StartCoroutine(StackBaggagesTopToBottom());
    }

    private IEnumerator StackBaggagesTopToBottom()
    {
        List<Transform> baggages = area2Controller.baggages;

        // En üstteki valiz ilk düþsün diye listeyi ters çeviriyoruz
        baggages.Reverse();

        for (int i = 0; i < baggages.Count; i++)
        {
            Transform bag = baggages[i];

            // Baþlangýç pozisyonu (player’ýn elindeki yer)
            Vector3 startPos = bag.position;

            // Hedef pozisyon (makine önünde aþaðýdan yukarýya doðru dizilecek)
            Vector3 targetPos = machineStackPoint.position + Vector3.up * (i * stackHeight);

            // Önce yukarý zýplasýn sonra aþaðý insin diye ara nokta:
            Vector3 jumpPos = targetPos + Vector3.up * jumpHeight;

            // Parent'ý makineye geçiriyoruz
            bag.SetParent(machineStackPoint);

            float t = 0;
            while (t < 1f)
            {
                t += Time.deltaTime / moveDuration;

                // Hareket yönü (yatay + dikey ayrý)
                Vector3 horizontalPos = Vector3.Lerp(startPos, targetPos, t);

                // Yüksekliði curve’e göre belirle
                float heightFactor = jumpCurve.Evaluate(t);
                float currentHeight = Mathf.Lerp(0f, jumpHeight, heightFactor);

                // Dikey eksene ekle
                bag.position = new Vector3(horizontalPos.x, horizontalPos.y + currentHeight, horizontalPos.z);

                yield return null;
            }

            // Pozisyonu kesinleþtir
            bag.localPosition = Vector3.up * (i * stackHeight);
        }

        Debug.Log("? Valizler yukarýdan aþaðý doðru dizildi!");

        if (colliderToDisable != null) colliderToDisable.enabled = false;
        if (objectToEnable != null) objectToEnable.SetActive(true);
        if (imageToWhite != null) imageToWhite.color = Color.white;
        if (imageToGreen != null) imageToGreen.color = Color.green;
        animator.SetBool("hasBaggage", false);

    }
}

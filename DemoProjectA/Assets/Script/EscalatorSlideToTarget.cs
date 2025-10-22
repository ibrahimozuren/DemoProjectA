using UnityEngine;

public class EscalatorSlideToTarget : MonoBehaviour
{
    [Header("Ayarlar")]
    public Transform target;            
    public float rideSpeed = 3f;        
    public bool disablePlayerMovement = true;
    public Animator animator;

    private Rigidbody playerRb;
    private Transform playerTransform;
    private PlayerMovement playerMovementScript;
    private bool isRiding = false;

    void OnTriggerEnter(Collider other) // karakter triggera girince hedefe süzülmeye baþlar
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("isRunning", false);
            playerRb = other.attachedRigidbody;
            playerTransform = other.transform;
            playerMovementScript = other.GetComponent<PlayerMovement>();

            if (playerRb != null)
            {
                playerRb.useGravity = false;
                playerRb.velocity = Vector3.zero;
            }

            if (disablePlayerMovement && playerMovementScript != null)
                playerMovementScript.enabled = false;

            isRiding = true; // FixedUpdate için süzülme parametresi
        }
    }

    void FixedUpdate()
    {
        if (!isRiding || playerTransform == null || target == null) return;

        Vector3 direction = (target.position - playerTransform.position).normalized;

        // Yatay düzlemde dönüþ
        Vector3 lookDir = new Vector3(direction.x, 0, direction.z);
        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            playerTransform.rotation = Quaternion.Slerp(playerTransform.rotation, targetRotation, Time.fixedDeltaTime * 10f);
        }

        // Hedefe süzülme
        float step = rideSpeed * Time.fixedDeltaTime;
        playerRb.MovePosition(playerTransform.position + direction * step);

        if (Vector3.Distance(playerTransform.position, target.position) < 0.1f)
        {
            EndRide();
        }
    }


    void EndRide() // belirli noktaya gelince dur
    {
        if (playerRb != null)
        {
            playerRb.useGravity = true;
            playerRb.velocity = Vector3.zero;
        }

        if (disablePlayerMovement && playerMovementScript != null)
            playerMovementScript.enabled = true;

        // Rotation'ý kesin olarak hedefe sabitle
        if (playerTransform != null && target != null)
        {
            Vector3 finalDir = target.position - playerTransform.position;
            finalDir.y = 0f;
            if (finalDir.sqrMagnitude > 0.001f)
            {
                playerTransform.rotation = Quaternion.LookRotation(finalDir);
            }
        }

        isRiding = false;
        playerRb = null;
        playerTransform = null;
        playerMovementScript = null;
    }


}

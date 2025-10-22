using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public DynamicJoystick joystick;
    public float moveSpeed = 5f;
    public float deadZone = 0.05f;
    public float rotationSpeed = 6f;
    public Animator animator;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate; // daha yumuþak görünüm
    }

    void FixedUpdate() // karakter hareketi ve animasyon ayarý
    {
        Vector2 input = joystick.inputDirection;

        if (input.magnitude < deadZone)
        {
            animator.SetBool("isRunning", false);
            return;
        }

        Transform camT = Camera.main.transform;
        Vector3 camForward = camT.forward;
        Vector3 camRight = camT.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camRight * input.x + camForward * input.y;
        float inputMag = Mathf.Clamp01(input.magnitude);
        Vector3 movement = moveDir.normalized * moveSpeed * inputMag * Time.fixedDeltaTime;

        // Rigidbody'yi fiziksel olarak taþý
        rb.MovePosition(rb.position + movement);

        // Yumuþak dönüþ
        if (moveDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }
}
